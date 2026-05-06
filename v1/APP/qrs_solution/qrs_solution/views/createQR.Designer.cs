namespace qrs_solution.views
{
    partial class createQR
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(createQR));
            lblCodSAP = new Label();
            lblSerial = new Label();
            lblYear = new Label();
            lblRevision = new Label();
            lblSupSAP = new Label();
            txtCodSAP = new TextBox();
            txtYear = new TextBox();
            txtSupSAP = new TextBox();
            numSerial = new NumericUpDown();
            btnCreate = new Button();
            txtRevision = new TextBox();
            copyright = new Label();
            ((System.ComponentModel.ISupportInitialize)numSerial).BeginInit();
            SuspendLayout();
            // 
            // lblCodSAP
            // 
            lblCodSAP.AutoSize = true;
            lblCodSAP.Font = new Font("Arial", 11F);
            lblCodSAP.Location = new Point(115, 101);
            lblCodSAP.Name = "lblCodSAP";
            lblCodSAP.Size = new Size(133, 25);
            lblCodSAP.TabIndex = 10;
            lblCodSAP.Text = "Código SAP";
            // 
            // lblSerial
            // 
            lblSerial.AutoSize = true;
            lblSerial.Font = new Font("Arial", 11F);
            lblSerial.Location = new Point(115, 151);
            lblSerial.Name = "lblSerial";
            lblSerial.Size = new Size(123, 25);
            lblSerial.TabIndex = 11;
            lblSerial.Text = "Nº de Serie";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Arial", 11F);
            lblYear.Location = new Point(115, 198);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(193, 25);
            lblYear.TabIndex = 12;
            lblYear.Text = "Año de fabricación";
            // 
            // lblRevision
            // 
            lblRevision.AutoSize = true;
            lblRevision.Font = new Font("Arial", 11F);
            lblRevision.Location = new Point(115, 250);
            lblRevision.Name = "lblRevision";
            lblRevision.Size = new Size(95, 25);
            lblRevision.TabIndex = 13;
            lblRevision.Text = "Revisión";
            // 
            // lblSupSAP
            // 
            lblSupSAP.AutoSize = true;
            lblSupSAP.Font = new Font("Arial", 11F);
            lblSupSAP.Location = new Point(115, 300);
            lblSupSAP.Name = "lblSupSAP";
            lblSupSAP.Size = new Size(272, 25);
            lblSupSAP.TabIndex = 14;
            lblSupSAP.Text = "Código SAP del proveedor";
            // 
            // txtCodSAP
            // 
            txtCodSAP.Font = new Font("Arial", 11F);
            txtCodSAP.Location = new Point(435, 98);
            txtCodSAP.Name = "txtCodSAP";
            txtCodSAP.Size = new Size(180, 33);
            txtCodSAP.TabIndex = 1;
            txtCodSAP.KeyUp += txtCodSAP_KeyUp;
            // 
            // txtYear
            // 
            txtYear.Font = new Font("Arial", 11F);
            txtYear.Location = new Point(435, 195);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(180, 33);
            txtYear.TabIndex = 3;
            // 
            // txtSupSAP
            // 
            txtSupSAP.Font = new Font("Arial", 11F);
            txtSupSAP.Location = new Point(435, 297);
            txtSupSAP.Name = "txtSupSAP";
            txtSupSAP.Size = new Size(180, 33);
            txtSupSAP.TabIndex = 5;
            // 
            // numSerial
            // 
            numSerial.Font = new Font("Arial", 11F);
            numSerial.Location = new Point(435, 149);
            numSerial.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numSerial.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSerial.Name = "numSerial";
            numSerial.Size = new Size(180, 33);
            numSerial.TabIndex = 2;
            numSerial.TextAlign = HorizontalAlignment.Center;
            numSerial.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCreate
            // 
            btnCreate.BackColor = SystemColors.ActiveCaptionText;
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatStyle = FlatStyle.Popup;
            btnCreate.Font = new Font("Arial", 20F);
            btnCreate.ForeColor = SystemColors.ButtonHighlight;
            btnCreate.Location = new Point(115, 388);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(500, 108);
            btnCreate.TabIndex = 6;
            btnCreate.Text = "CREAR QR";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // txtRevision
            // 
            txtRevision.Font = new Font("Arial", 11F);
            txtRevision.Location = new Point(435, 247);
            txtRevision.Name = "txtRevision";
            txtRevision.Size = new Size(180, 33);
            txtRevision.TabIndex = 4;
            // 
            // copyright
            // 
            copyright.BackColor = Color.FromArgb(64, 64, 64);
            copyright.Font = new Font("Segoe UI", 11F);
            copyright.ForeColor = SystemColors.ButtonHighlight;
            copyright.Location = new Point(-4, 549);
            copyright.Name = "copyright";
            copyright.Size = new Size(754, 113);
            copyright.TabIndex = 15;
            copyright.Text = "© 2026 Marcos Rodriguez. Todos los derechos reservados.";
            copyright.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // createQR
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aquamarine;
            ClientSize = new Size(743, 661);
            Controls.Add(copyright);
            Controls.Add(txtRevision);
            Controls.Add(btnCreate);
            Controls.Add(numSerial);
            Controls.Add(txtSupSAP);
            Controls.Add(txtYear);
            Controls.Add(txtCodSAP);
            Controls.Add(lblSupSAP);
            Controls.Add(lblRevision);
            Controls.Add(lblYear);
            Controls.Add(lblSerial);
            Controls.Add(lblCodSAP);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "createQR";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Creacion";
            ((System.ComponentModel.ISupportInitialize)numSerial).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodSAP;
        private Label lblSerial;
        private Label lblYear;
        private Label lblRevision;
        private Label lblSupSAP;
        private TextBox txtCodSAP;
        private TextBox txtYear;
        private TextBox txtSupSAP;
        private NumericUpDown numSerial;
        private Button btnCreate;
        private TextBox txtRevision;
        private Label copyright;
    }
}