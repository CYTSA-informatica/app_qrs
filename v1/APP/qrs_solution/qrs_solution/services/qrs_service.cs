using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using qrs_solution.models;


namespace qrs_solution.services
{
    internal class TokenResponse
    {
        public string access_token { get; set; } = "";
        public string token_type { get; set; } = "";
        public int expires_in_minutes { get; set; }
    }

    internal class Qrs_service
    {
        public static bool IsOfflineMode { get; set; } = false;

        private readonly HttpClient _httpClient;
        private string _authUser = "";
        private string _authPassword = "";
        private string _rutaLocal = "datos_locales.csv"; // Fallback path

        public static string GetEnvVariable(string variableName, string defaultValue = "")
        {
            string envPath = ".env"; // Fallback por defecto
            string dir = AppDomain.CurrentDomain.BaseDirectory;

            while (!string.IsNullOrEmpty(dir))
            {
                string testPath = System.IO.Path.Combine(dir, ".env");
                if (System.IO.File.Exists(testPath))
                {
                    envPath = testPath;
                    break;
                }

                var parent = System.IO.Directory.GetParent(dir);
                if (parent == null) break;
                dir = parent.FullName;
            }

            if (System.IO.File.Exists(envPath))
            {
                foreach (var line in System.IO.File.ReadAllLines(envPath))
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
                    var parts = line.Split('=', 2);
                    if (parts.Length != 2) continue;

                    if (parts[0].Trim() == variableName) return parts[1].Trim();
                }
            }

            return defaultValue;
        }

        public Qrs_service()
        {
            string baseUrl = GetEnvVariable("API_URL", "http://localhost:5000/");
            _authUser = GetEnvVariable("API_USER", "");
            _authPassword = GetEnvVariable("API_PASSWORD", "");
            _rutaLocal = GetEnvVariable("RUTA_REMOTA", "datos_locales.csv");

            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        private void SetBearerToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<string> GetRootAsync()
        {
            var response = await _httpClient.GetAsync("");
            if (!response.IsSuccessStatusCode) return string.Empty;
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> GetHealthAsync()
        {
            var response = await _httpClient.GetAsync("health");
            if (!response.IsSuccessStatusCode) return string.Empty;
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<TokenResponse> PostTokenAsync()
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "token");
                var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_authUser}:{_authPassword}"));
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authValue);

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode) return new TokenResponse { access_token = "LOCAL_FALLBACK" };
                return await response.Content.ReadFromJsonAsync<TokenResponse>() ?? new TokenResponse();
            }
            catch (Exception)
            {
                return new TokenResponse { access_token = "LOCAL_FALLBACK" };
            }
        }

        public async Task<List<Qr>> GetQrsAsync(string token)
        {
            SetBearerToken(token);
            var response = await _httpClient.GetAsync("qrs");
            if (!response.IsSuccessStatusCode) return new List<Qr>();
            return await response.Content.ReadFromJsonAsync<List<Qr>>() ?? [];
        }

        public async Task<Qr> GetQrByIdAsync(string token, string id)
        {
            SetBearerToken(token);
            var response = await _httpClient.GetAsync($"qrs/{id}");
            if (!response.IsSuccessStatusCode) return new Qr();
            return await response.Content.ReadFromJsonAsync<Qr>() ?? new Qr();
        }

        public async Task<int> GetMaxSerialAsync(string token, string codeSAP)
        {
            if (IsOfflineMode)
            {
                var qrs = ReadLocalCsv().Where(q => q.CodeSAP == codeSAP).ToList();
                return qrs.Any() ? qrs.Max(q => q.Serial) : 0;
            }

            try
            {
                SetBearerToken(token);
                var response = await _httpClient.GetAsync($"qrs/ser/{codeSAP}");
                if (!response.IsSuccessStatusCode) throw new Exception();
                return await response.Content.ReadFromJsonAsync<int>();
            }
            catch(Exception)
            {
                var qrs = ReadLocalCsv().Where(q => q.CodeSAP == codeSAP).ToList();
                return qrs.Any() ? qrs.Max(q => q.Serial) : 0;
            }
        }

        public async Task<Qr> GetQrByCodeAndSerialAsync(string token, string codeSAP, int serial)
        {
            if (IsOfflineMode)
            {
                return ReadLocalCsv().FirstOrDefault(q => q.CodeSAP == codeSAP && q.Serial == serial) ?? new Qr();
            }

            try
            {
                SetBearerToken(token);
                var response = await _httpClient.GetAsync($"qrs/cod/{codeSAP}/{serial}");
                if (!response.IsSuccessStatusCode) throw new Exception();
                return await response.Content.ReadFromJsonAsync<Qr>() ?? new Qr();
            }
            catch(Exception)
            {
                return ReadLocalCsv().FirstOrDefault(q => q.CodeSAP == codeSAP && q.Serial == serial) ?? new Qr();
            }
        }

        public async Task<Qr> CreateQrAsync(string token, Qr qr)
        {
            if (IsOfflineMode)
            {
                if (string.IsNullOrEmpty(qr.Id)) qr.Id = Guid.NewGuid().ToString();
                if (qr.CreatedAt == default) qr.CreatedAt = DateTime.UtcNow;
                AppendToLocalCsv(qr);
                return qr;
            }

            try
            {
                SetBearerToken(token);
                var response = await _httpClient.PostAsJsonAsync("qrs", qr);
                if (!response.IsSuccessStatusCode) throw new Exception();
                return await response.Content.ReadFromJsonAsync<Qr>() ?? new Qr();
            }
            catch(Exception)
            {
                if (string.IsNullOrEmpty(qr.Id)) qr.Id = Guid.NewGuid().ToString();
                if (qr.CreatedAt == default) qr.CreatedAt = DateTime.UtcNow;
                AppendToLocalCsv(qr);
                return qr;
            }
        }

        public async Task<Qr> UpdateQrAsync(string token, string id, Qr qr)
        {
            SetBearerToken(token);
            var response = await _httpClient.PutAsJsonAsync($"qrs/{id}", qr);
            if (!response.IsSuccessStatusCode) return new Qr();
            return await response.Content.ReadFromJsonAsync<Qr>() ?? new Qr();
        }

        public async Task<bool> DeleteQrAsync(string token, string id)
        {
            SetBearerToken(token);
            var response = await _httpClient.DeleteAsync($"qrs/{id}");
            if (!response.IsSuccessStatusCode) return false;
            var responseStr = await response.Content.ReadAsStringAsync();
            return bool.TryParse(responseStr, out bool result) && result;
        }

        public async Task SyncLocalDataAsync(string token)
        {
            if (!File.Exists(_rutaLocal)) return;

            var localQrs = ReadLocalCsv();
            if (localQrs.Count == 0) return;

            var failedQrs = new List<Qr>();

            foreach (var qr in localQrs)
            {
                try
                {
                    SetBearerToken(token);
                    var response = await _httpClient.PostAsJsonAsync("qrs", qr);
                    if (!response.IsSuccessStatusCode)
                    {
                        failedQrs.Add(qr);
                    }
                }
                catch
                {
                    failedQrs.Add(qr);
                }
            }

            try
            {
                if (failedQrs.Count == 0)
                {
                    File.Delete(_rutaLocal);
                }
                else
                {
                    File.Delete(_rutaLocal);
                    foreach (var failedQr in failedQrs)
                    {
                        AppendToLocalCsv(failedQr);
                    }
                }
            }
            catch { }
        }

        private void AppendToLocalCsv(Qr qr)
        {
            try
            {
                var directory = Path.GetDirectoryName(_rutaLocal);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                bool writeHeader = !File.Exists(_rutaLocal);
                using (var sw = new StreamWriter(_rutaLocal, true, Encoding.UTF8))
                {
                    if (writeHeader) sw.WriteLine("Id;CodeSAP;Serial;Year;Revision;SupSAP;CreatedAt");
                    sw.WriteLine($"{qr.Id};{qr.CodeSAP};{qr.Serial};{qr.Year};{qr.Revision};{qr.SupSAP};{qr.CreatedAt:O}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al escribir en la ruta ({_rutaLocal}): {ex.Message}", "Error archivo local", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Qr> ReadLocalCsv()
        {
            var list = new List<Qr>();
            if (!File.Exists(_rutaLocal)) return list;
            var lines = File.ReadAllLines(_rutaLocal);
            foreach(var line in lines.Skip(1))
            {
                var p = line.Split(';');
                if (p.Length >= 7)
                {
                    DateTime.TryParse(p[6], out var dt);
                    int.TryParse(p[2], out var serial);
                    list.Add(new Qr {
                        Id = p[0], CodeSAP = p[1], Serial = serial, Year = p[3], Revision = p[4], SupSAP = p[5], CreatedAt = dt
                    });
                }
            }
            return list;
        }
    }
}
