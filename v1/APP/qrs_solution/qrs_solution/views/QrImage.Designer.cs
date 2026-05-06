namespace qrs_solution.views
{
    partial class QrImage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QrImage));
            picQrImage = new PictureBox();
            btnPrint = new Button();
            logoCytsa = new PictureBox();
            copyright = new Label();
            ((System.ComponentModel.ISupportInitialize)picQrImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logoCytsa).BeginInit();
            SuspendLayout();
            // 
            // picQrImage
            // 
            picQrImage.Image = Properties.Resources.qrdefault;
            picQrImage.Location = new Point(135, 118);
            picQrImage.Name = "picQrImage";
            picQrImage.Size = new Size(315, 315);
            picQrImage.SizeMode = PictureBoxSizeMode.StretchImage;
            picQrImage.TabIndex = 0;
            picQrImage.TabStop = false;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.Black;
            btnPrint.Cursor = Cursors.Hand;
            btnPrint.FlatStyle = FlatStyle.Popup;
            btnPrint.Font = new Font("Arial", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrint.ForeColor = SystemColors.ButtonHighlight;
            btnPrint.Location = new Point(26, 21);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(205, 69);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "Imprimir";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // logoCytsa
            // 
            logoCytsa.BackgroundImageLayout = ImageLayout.None;
            logoCytsa.Image = Properties.Resources.cytsa;
            logoCytsa.Location = new Point(500, -7);
            logoCytsa.Name = "logoCytsa";
            logoCytsa.Size = new Size(150, 138);
            logoCytsa.SizeMode = PictureBoxSizeMode.StretchImage;
            logoCytsa.TabIndex = 2;
            logoCytsa.TabStop = false;
            // 
            // copyright
            // 
            copyright.BackColor = Color.FromArgb(64, 64, 64);
            copyright.Font = new Font("Segoe UI", 11F);
            copyright.ForeColor = SystemColors.ButtonHighlight;
            copyright.Location = new Point(-4, 505);
            copyright.Name = "copyright";
            copyright.Size = new Size(645, 113);
            copyright.TabIndex = 16;
            copyright.Text = "© 2026 Marcos Rodriguez. Todos los derechos reservados.";
            copyright.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // QrImage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aquamarine;
            ClientSize = new Size(642, 612);
            Controls.Add(copyright);
            Controls.Add(logoCytsa);
            Controls.Add(btnPrint);
            Controls.Add(picQrImage);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "QrImage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QR";
            ((System.ComponentModel.ISupportInitialize)picQrImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)logoCytsa).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picQrImage;
        private Button btnPrint;
        private PictureBox logoCytsa;
        private Label copyright;
    }
}