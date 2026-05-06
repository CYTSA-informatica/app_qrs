using qrs_solution.models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Text.Json;
using QRCoder;

namespace qrs_solution.utils
{
    internal class qrGenerator
    {
        public qrGenerator()
        {
        }

        public static Image generateQR(Qr data)
        {
            // Serialize the QR data to a JSON string or format it as needed
            string payload = data.ToString();

            MessageBox.Show($"Generating QR for: {payload}", "QR Generation", MessageBoxButtons.OK, MessageBoxIcon.Information);

            using (QRCodeGenerator generator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    // Generar la imagen del código QR
                    // Habilitamos drawQuietZones=false para eliminar el margen blanco automático.
                    Bitmap qrCodeOriginal = qrCode.GetGraphic(20, Color.Black, Color.White, drawQuietZones: false);

                    // Calculamos el ancho de la imagen final (manteniendo el ancho original como base de nuestro "lienzo")
                    int imageWidth = qrCodeOriginal.Width;
                    float qrSizeRatio = 0.30f;
                    // Ajustamos el tamaño del QR al 70% del ancho para que el texto resalte más en proporción
                    int qrNewSize = (int)(imageWidth * qrSizeRatio);
                    Bitmap qrCodeImage = new Bitmap(qrCodeOriginal, new Size(qrNewSize, qrNewSize));

                    // Add text below the QR code image
                    int margin = 5; 
                    Font font = new Font("Arial", 30, FontStyle.Bold); 

                    // Create a non-disposed generic bitmap to hold the entire graphic
                    Bitmap finalImage = new Bitmap(1, 1);
                    using (Graphics tempGraphics = Graphics.FromImage(finalImage))
                    {
                        SizeF textSize = tempGraphics.MeasureString(payload, font);

                        // Forzamos al texto a escalar para ocupar todo el ancho (- margen de 10px) 
                        float scaleRatio = (imageWidth - 10) / textSize.Width;
                        float newSize = font.Size * qrSizeRatio;
                        font = new Font(font.FontFamily, newSize, font.Style);
                        textSize = tempGraphics.MeasureString(payload, font);

                        // La altura de la imagen final es el alto del QR (70%) + margen + el alto del texto ya escalado
                        int imageHeight = qrCodeImage.Height + (int)textSize.Height + margin;
                        finalImage = new Bitmap(imageWidth, imageHeight);

                        using (Graphics g = Graphics.FromImage(finalImage))
                        {
                            g.Clear(Color.White); // Fondo blanco

                            // Centramos el código QR horizontalmente
                            int qrX = (imageWidth - qrCodeImage.Width) / 2;
                            g.DrawImage(qrCodeImage, qrX, 0);

                            // Centramos el texto horizontalmente
                            float textX = (imageWidth - textSize.Width) / 2;
                            float textY = qrCodeImage.Height + margin;

                            g.DrawString(payload, font, Brushes.Black, new PointF(Math.Max(0, textX), textY));
                        }
                    }

                    return finalImage;
                }
            }
        }
    }
}
