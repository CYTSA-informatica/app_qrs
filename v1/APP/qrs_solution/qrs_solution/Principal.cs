using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace qrs_solution
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Enabled = false; // Deshabilitar la interfaz mientras se sincroniza
            
            var qrsService = new services.Qrs_service();
            var token = await qrsService.PostTokenAsync();
      
            if (token != null && token.access_token == "LOCAL_FALLBACK")
            {
                services.Qrs_service.IsOfflineMode = true;
                MessageBox.Show("No se pudo conectar a la API. Los registros se guardarán y buscarán de forma remota/local (RUTA_REMOTA).", 
                                "Modo Local (Sin red)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (token != null)
            {
                services.Qrs_service.IsOfflineMode = false;
                await qrsService.SyncLocalDataAsync(token.access_token);
            }
            this.Enabled = true;
            
        }

        private void create_Click(object sender, EventArgs e)
        {
            using (var formCreate = new views.createQR())
            {
                this.Hide();
                formCreate.ShowDialog();
                this.Show();
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            using (var formSearch = new views.searchQR())
            {
                this.Hide();
                formSearch.ShowDialog();
                this.Show();
            }
        }
    }
}
