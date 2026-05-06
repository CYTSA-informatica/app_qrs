using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using qrs_solution.models;
using qrs_solution.services;
using qrs_solution.utils;

namespace qrs_solution.views
{
    public partial class createQR : Form
    {
        private Qrs_service qrsService = new Qrs_service();
        private string _token = "";

        public createQR()
        {
            InitializeComponent();
            txtSupSAP.Text = Qrs_service.GetEnvVariable("NUM_SUP_DEF", "4.945");
        }

        private async Task EnsureTokenAsync()
        {
            if (string.IsNullOrEmpty(_token))
            {
                var tokenResponse = await qrsService.PostTokenAsync();
                if (tokenResponse != null)
                {
                    _token = tokenResponse.access_token;
                }
                else
                {
                    MessageBox.Show("No se pudo obtener el token de autenticación.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodSAP.Text) || 
                numSerial.Value <= 0 || 
                string.IsNullOrWhiteSpace(txtYear.Text) || 
                string.IsNullOrWhiteSpace(txtRevision.Text) || 
                string.IsNullOrWhiteSpace(txtSupSAP.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios: Código SAP, Número de Serie, Año, Revisión y Código SAP del Proveedor.", "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnCreate.Enabled = false; // Evitar múltiples clics
            this.Cursor = Cursors.WaitCursor;
            await EnsureTokenAsync();
            if (string.IsNullOrEmpty(_token)) return;

            Qr newRegister = new Qr (
                Guid.NewGuid().ToString(),
                txtCodSAP.Text,
                (int)numSerial.Value,
                txtYear.Text,
                txtRevision.Text,
                txtSupSAP.Text,
                DateTime.Now
            );
            bool aux = false;
            try
            {
                var result = await qrsService.CreateQrAsync(_token, newRegister);
                aux = result != null;
            }
            catch (Exception)
            {
            }
            Image Qr = qrGenerator.generateQR(newRegister);
            if (!aux)
            {
                MessageBox.Show("Hubo un error al persistir el QR. Se creará el Qr pero no se guardara en la bd ni en local, contacte con el desarrollador de la app", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            btnCreate.Enabled = true; // Rehabilitar el botón
            this.Cursor = Cursors.Default;
            if (Qr != null)
            {
                using (var formQrImage = new views.QrImage(Qr, newRegister.ToString()))
                {
                    formQrImage.ShowDialog();
                }
            }
        }

        private async void txtCodSAP_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                await EnsureTokenAsync();
                if (!string.IsNullOrEmpty(_token)) 
                {
                    numSerial.Value = (await this.qrsService.GetMaxSerialAsync(_token, txtCodSAP.Text)) + 1;
                }
            }
        }
    }
}
