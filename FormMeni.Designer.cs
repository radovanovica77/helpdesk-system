namespace HelpdeskSystem
{
    partial class FormMeni
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            btnTiketi = new Button();
            btnKorisnici = new Button();
            btnTehnicari = new Button();
            btnOdjava = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(63, 42);
            label1.Name = "label1";
            label1.Size = new Size(380, 33);
            label1.TabIndex = 0;
            label1.Text = "HELPDESK SISTEM - MENI";
            // 
            // btnTiketi
            // 
            btnTiketi.BackColor = Color.FromArgb(128, 255, 128);
            btnTiketi.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTiketi.Location = new Point(150, 100);
            btnTiketi.Name = "btnTiketi";
            btnTiketi.Size = new Size(200, 50);
            btnTiketi.TabIndex = 1;
            btnTiketi.Text = "📋 Tiketi";
            btnTiketi.UseVisualStyleBackColor = false;
            btnTiketi.Click += btnTiketi_Click;
            // 
            // btnKorisnici
            // 
            btnKorisnici.BackColor = SystemColors.ActiveCaption;
            btnKorisnici.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKorisnici.Location = new Point(150, 170);
            btnKorisnici.Name = "btnKorisnici";
            btnKorisnici.Size = new Size(200, 50);
            btnKorisnici.TabIndex = 2;
            btnKorisnici.Text = "👤 Korisnici";
            btnKorisnici.UseVisualStyleBackColor = false;
            btnKorisnici.Click += btnKorisnici_Click;
            // 
            // btnTehnicari
            // 
            btnTehnicari.BackColor = Color.FromArgb(255, 192, 128);
            btnTehnicari.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTehnicari.Location = new Point(150, 240);
            btnTehnicari.Name = "btnTehnicari";
            btnTehnicari.Size = new Size(200, 50);
            btnTehnicari.TabIndex = 3;
            btnTehnicari.Text = "🔧 Tehničari";
            btnTehnicari.UseVisualStyleBackColor = false;
            btnTehnicari.Click += btnTehnicari_Click;
            // 
            // btnOdjava
            // 
            btnOdjava.BackColor = Color.Silver;
            btnOdjava.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOdjava.Location = new Point(175, 310);
            btnOdjava.Name = "btnOdjava";
            btnOdjava.Size = new Size(150, 40);
            btnOdjava.TabIndex = 4;
            btnOdjava.Text = "🚪 Odjavi se";
            btnOdjava.UseVisualStyleBackColor = false;
            btnOdjava.Click += btnOdjava_Click;
            // 
            // FormMeni
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 400);
            Controls.Add(btnOdjava);
            Controls.Add(btnTehnicari);
            Controls.Add(btnKorisnici);
            Controls.Add(btnTiketi);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMeni";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Helpdesk System - Glavni Meni";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Button btnTiketi;
        private Button btnKorisnici;
        private Button btnTehnicari;
        private Button btnOdjava;
    }
}