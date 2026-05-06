using qrs_solution.services;
using qrs_solution.utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using qrs_solution.models;
using qrs_solution.views;

namespace qrs_solution.views
{
    public partial class searchQR : Form
    {
        private Qrs_service qrsService = new Qrs_service();
        private string _token = "";

        public searchQR()
        {
            InitializeComponent();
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
        private void btnCreate_Click(object sender, EventArgs e)
        {
            btnCreate.Enabled = false; // Evitar múltiples clics
            this.Cursor = Cursors.WaitCursor;
            Qr newRegister = new Qr();
            try
            {
                newRegister = new Qr(
                    respCodSAP.Text,
                    int.Parse(respSerial.Text),
                    respYear.Text,
                    respRevision.Text,
                    respSupSAP.Text
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear el nuevo registro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Image Qr = qrGenerator.generateQR(newRegister);
            btnCreate.Enabled = true;
            this.Cursor = Cursors.Default;
            if (Qr != null)
            {
                using (var formQrImage = new views.QrImage(Qr, newRegister.ToString()))
                {
                    formQrImage.ShowDialog();
                }
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            btnSearch.Enabled = false;
            this.Cursor = Cursors.WaitCursor;
            await EnsureTokenAsync();
            if (string.IsNullOrEmpty(_token)) return;
            Qr resp = new Qr();
            try
            {
                if((int)numSerial.Value == 0)
                {
                    numSerial.Value = await this.qrsService.GetMaxSerialAsync(_token, txtCodSAP.Text);
                }
                resp = await this.qrsService.GetQrByCodeAndSerialAsync(_token, txtCodSAP.Text, (int)numSerial.Value);
            }
            catch (Exception)
            {
            }
            if (resp != null) {
                respCodSAP.Text = resp.CodeSAP;
                respSerial.Text = resp.Serial.ToString();
                respYear.Text = resp.Year;
                respRevision.Text = resp.Revision;
                respSupSAP.Text = resp.SupSAP;
            }
            else
            {
                MessageBox.Show("No se encontro el registro en la base de datos. Por favor, cree el registro", "Error en la busqueda", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            }
            btnSearch.Enabled = true; // Evitar múltiples clics
            this.Cursor = Cursors.Default;
        }
    }
}
