namespace qrs_solution.views
{
    partial class searchQR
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(searchQR));
            btnCreate = new Button();
            numSerial = new NumericUpDown();
            txtCodSAP = new TextBox();
            lblSerial = new Label();
            lblCodSAP = new Label();
            lblSupSAP = new Label();
            lblRevision = new Label();
            lblYear = new Label();
            label1 = new Label();
            label2 = new Label();
            respSupSAP = new Label();
            respRevision = new Label();
            respYear = new Label();
            respSerial = new Label();
            respCodSAP = new Label();
            btnSearch = new Button();
            logoCytsa = new PictureBox();
            copyright = new Label();
            ((System.ComponentModel.ISupportInitialize)numSerial).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logoCytsa).BeginInit();
            SuspendLayout();
            // 
            // btnCreate
            // 
            btnCreate.BackColor = SystemColors.ActiveCaptionText;
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatStyle = FlatStyle.Popup;
            btnCreate.Font = new Font("Arial", 20F);
            btnCreate.ForeColor = SystemColors.ButtonHighlight;
            btnCreate.Location = new Point(398, 366);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(357, 108);
            btnCreate.TabIndex = 14;
            btnCreate.Text = "CREAR QR";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // numSerial
            // 
            numSerial.Font = new Font("Arial", 11F);
            numSerial.Location = new Point(424, 102);
            numSerial.Name = "numSerial";
            numSerial.Size = new Size(180, 33);
            numSerial.TabIndex = 13;
            numSerial.TextAlign = HorizontalAlignment.Center;
            // 
            // txtCodSAP
            // 
            txtCodSAP.Font = new Font("Arial", 11F);
            txtCodSAP.Location = new Point(424, 51);
            txtCodSAP.Name = "txtCodSAP";
            txtCodSAP.Size = new Size(180, 33);
            txtCodSAP.TabIndex = 12;
            // 
            // lblSerial
            // 
            lblSerial.AutoSize = true;
            lblSerial.Font = new Font("Arial", 11F);
            lblSerial.Location = new Point(157, 104);
            lblSerial.Name = "lblSerial";
            lblSerial.Size = new Size(123, 25);
            lblSerial.TabIndex = 16;
            lblSerial.Text = "Nº de Serie";
            // 
            // lblCodSAP
            // 
            lblCodSAP.AutoSize = true;
            lblCodSAP.Font = new Font("Arial", 11F);
            lblCodSAP.Location = new Point(157, 54);
            lblCodSAP.Name = "lblCodSAP";
            lblCodSAP.Size = new Size(133, 25);
            lblCodSAP.TabIndex = 15;
            lblCodSAP.Text = "Código SAP";
            // 
            // lblSupSAP
            // 
            lblSupSAP.AutoSize = true;
            lblSupSAP.Font = new Font("Arial", 11F);
            lblSupSAP.Location = new Point(559, 205);
            lblSupSAP.Name = "lblSupSAP";
            lblSupSAP.Size = new Size(196, 25);
            lblSupSAP.TabIndex = 21;
            lblSupSAP.Text = "SAP del proveedor";
            // 
            // lblRevision
            // 
            lblRevision.AutoSize = true;
            lblRevision.Font = new Font("Arial", 11F);
            lblRevision.Location = new Point(407, 205);
            lblRevision.Name = "lblRevision";
            lblRevision.Size = new Size(95, 25);
            lblRevision.TabIndex = 20;
            lblRevision.Text = "Revisión";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Arial", 11F);
            lblYear.Location = new Point(300, 205);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(52, 25);
            lblYear.TabIndex = 19;
            lblYear.Text = "Año";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 11F);
            label1.Location = new Point(195, 205);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
            label1.TabIndex = 18;
            label1.Text = "Serie";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 11F);
            label2.Location = new Point(60, 205);
            label2.Name = "label2";
            label2.Size = new Size(57, 25);
            label2.TabIndex = 17;
            label2.Text = "SAP";
            // 
            // respSupSAP
            // 
            respSupSAP.AutoSize = true;
            respSupSAP.Font = new Font("Arial", 11F);
            respSupSAP.Location = new Point(559, 255);
            respSupSAP.Name = "respSupSAP";
            respSupSAP.Size = new Size(0, 25);
            respSupSAP.TabIndex = 26;
            // 
            // respRevision
            // 
            respRevision.AutoSize = true;
            respRevision.Font = new Font("Arial", 11F);
            respRevision.Location = new Point(407, 255);
            respRevision.Name = "respRevision";
            respRevision.Size = new Size(0, 25);
            respRevision.TabIndex = 25;
            // 
            // respYear
            // 
            respYear.AutoSize = true;
            respYear.Font = new Font("Arial", 11F);
            respYear.Location = new Point(300, 255);
            respYear.Name = "respYear";
            respYear.Size = new Size(0, 25);
            respYear.TabIndex = 24;
            // 
            // respSerial
            // 
            respSerial.AutoSize = true;
            respSerial.Font = new Font("Arial", 11F);
            respSerial.Location = new Point(195, 255);
            respSerial.Name = "respSerial";
            respSerial.Size = new Size(0, 25);
            respSerial.TabIndex = 23;
            // 
            // respCodSAP
            // 
            respCodSAP.AutoSize = true;
            respCodSAP.Font = new Font("Arial", 11F);
            respCodSAP.Location = new Point(60, 255);
            respCodSAP.Name = "respCodSAP";
            respCodSAP.Size = new Size(0, 25);
            respCodSAP.TabIndex = 22;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveCaptionText;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Popup;
            btnSearch.Font = new Font("Arial", 20F);
            btnSearch.ForeColor = SystemColors.ButtonHighlight;
            btnSearch.Location = new Point(12, 366);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(357, 108);
            btnSearch.TabIndex = 27;
            btnSearch.Text = "BUSCAR QR";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // logoCytsa
            // 
            logoCytsa.BackgroundImageLayout = ImageLayout.None;
            logoCytsa.Image = Properties.Resources.cytsa;
            logoCytsa.Location = new Point(663, -3);
            logoCytsa.Name = "logoCytsa";
            logoCytsa.Size = new Size(150, 138);
            logoCytsa.SizeMode = PictureBoxSizeMode.StretchImage;
            logoCytsa.TabIndex = 28;
            logoCytsa.TabStop = false;
            // 
            // copyright
            // 
            copyright.BackColor = Color.FromArgb(64, 64, 64);
            copyright.Font = new Font("Segoe UI", 11F);
            copyright.ForeColor = SystemColors.ButtonHighlight;
            copyright.Location = new Point(-5, 511);
            copyright.Name = "copyright";
            copyright.Size = new Size(806, 113);
            copyright.TabIndex = 29;
            copyright.Text = "© 2026 Marcos Rodriguez. Todos los derechos reservados.";
            copyright.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // searchQR
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aquamarine;
            ClientSize = new Size(800, 618);
            Controls.Add(copyright);
            Controls.Add(logoCytsa);
            Controls.Add(btnSearch);
            Controls.Add(respSupSAP);
            Controls.Add(respRevision);
            Controls.Add(respYear);
            Controls.Add(respSerial);
            Controls.Add(respCodSAP);
            Controls.Add(lblSupSAP);
            Controls.Add(lblRevision);
            Controls.Add(lblYear);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(btnCreate);
            Controls.Add(numSerial);
            Controls.Add(txtCodSAP);
            Controls.Add(lblSerial);
            Controls.Add(lblCodSAP);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "searchQR";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Busqueda";
            ((System.ComponentModel.ISupportInitialize)numSerial).EndInit();
            ((System.ComponentModel.ISupportInitialize)logoCytsa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreate;
        private NumericUpDown numSerial;
        private TextBox txtCodSAP;
        private Label lblSerial;
        private Label lblCodSAP;
        private Label lblSupSAP;
        private Label lblRevision;
        private Label lblYear;
        private Label label1;
        private Label label2;
        private Label respSupSAP;
        private Label respRevision;
        private Label respYear;
        private Label respSerial;
        private Label respCodSAP;
        private Button btnSearch;
        private PictureBox logoCytsa;
        private Label copyright;
    }
}