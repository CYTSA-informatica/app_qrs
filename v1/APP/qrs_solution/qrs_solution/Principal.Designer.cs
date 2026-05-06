namespace qrs_solution
{
    partial class Principal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            create = new Button();
            search = new Button();
            logoCytsa = new PictureBox();
            copyright = new Label();
            ((System.ComponentModel.ISupportInitialize)logoCytsa).BeginInit();
            SuspendLayout();
            // 
            // create
            // 
            create.BackColor = Color.Black;
            create.Cursor = Cursors.Hand;
            create.FlatStyle = FlatStyle.Popup;
            create.Font = new Font("Arial", 20F);
            create.ForeColor = SystemColors.ButtonHighlight;
            create.Location = new Point(124, 140);
            create.Name = "create";
            create.Size = new Size(329, 118);
            create.TabIndex = 0;
            create.Text = "CREAR QR";
            create.UseVisualStyleBackColor = false;
            create.Click += create_Click;
            // 
            // search
            // 
            search.BackColor = Color.Black;
            search.Cursor = Cursors.Hand;
            search.FlatStyle = FlatStyle.Popup;
            search.Font = new Font("Arial", 20F);
            search.ForeColor = SystemColors.ButtonHighlight;
            search.Location = new Point(124, 279);
            search.Name = "search";
            search.Size = new Size(329, 118);
            search.TabIndex = 1;
            search.Text = "BUSCAR QR";
            search.UseVisualStyleBackColor = false;
            search.Click += search_Click;
            // 
            // logoCytsa
            // 
            logoCytsa.BackgroundImageLayout = ImageLayout.None;
            logoCytsa.Image = Properties.Resources.cytsa;
            logoCytsa.Location = new Point(124, -89);
            logoCytsa.Name = "logoCytsa";
            logoCytsa.Size = new Size(329, 312);
            logoCytsa.SizeMode = PictureBoxSizeMode.StretchImage;
            logoCytsa.TabIndex = 3;
            logoCytsa.TabStop = false;
            // 
            // copyright
            // 
            copyright.BackColor = Color.FromArgb(64, 64, 64);
            copyright.Font = new Font("Segoe UI", 11F);
            copyright.ForeColor = SystemColors.ButtonHighlight;
            copyright.Location = new Point(0, 441);
            copyright.Name = "copyright";
            copyright.Size = new Size(614, 113);
            copyright.TabIndex = 4;
            copyright.Text = "© 2026 Marcos Rodriguez. Todos los derechos reservados.";
            copyright.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Principal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aquamarine;
            ClientSize = new Size(610, 548);
            Controls.Add(copyright);
            Controls.Add(search);
            Controls.Add(create);
            Controls.Add(logoCytsa);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Principal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Principal";
            ((System.ComponentModel.ISupportInitialize)logoCytsa).EndInit();
            ResumeLayout(false);
        }
        #endregion

        private Button create;
        private Button search;
        private PictureBox logoCytsa;
        private Label copyright;
    }
}