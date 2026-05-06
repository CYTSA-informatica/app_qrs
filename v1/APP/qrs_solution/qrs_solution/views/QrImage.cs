using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace qrs_solution.views
{
    public partial class QrImage : Form
    {
        Image qrImage;
        string qrText; // Nuevo campo para el texto

        public QrImage(Image qrImage, string qrText = "")
        {
            this.qrImage = qrImage;
            this.qrText = qrText;
            InitializeComponent();
            this.picQrImage.Image = qrImage;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (qrImage == null) return;

            PrintDocument pd = new PrintDocument();
            // Deshabilitar los márgenes por defecto para que podamos pintar usando todo el ancho y alto
            pd.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0); 
            pd.PrintPage += new PrintPageEventHandler(PrintPage);

            using (PrintDialog printDialog = new PrintDialog())
            {
                printDialog.Document = pd;
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    pd.Print();
                }
            }
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            if (qrImage != null)
            {
                // Obtenemos el tamaño real imprimible, ignorando los márgenes, para apurar a los bordes
                int printWidth = e.PageBounds.Width;
                int printHeight = e.PageBounds.Height;

                // Calculamos la proporción para escalar la imagen para que llene la etiqueta
                float proportionWidth = (float)printWidth / qrImage.Width;
                float proportionHeight = (float)printHeight / qrImage.Height;

                // Usamos la proporción menor para no deformar la imagen ni salirnos de la etiqueta
                float proportion = Math.Min(proportionWidth, proportionHeight);

                int finalWidth = (int)(qrImage.Width * proportion);
                int finalHeight = (int)(qrImage.Height * proportion);

                // Centramos la imagen en caso de que quede espacio (arriba/abajo o izquierda/derecha)
                int x = (printWidth - finalWidth) / 2;
                int y = (printHeight - finalHeight) / 2;

                // Dibuja la imagen escalada para ajustarse al tamaño de la etiqueta
                e.Graphics.DrawImage(qrImage, x, y, finalWidth, finalHeight);
            }
        }
    }
}
