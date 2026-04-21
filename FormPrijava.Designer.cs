namespace HelpdeskSystem
{
    partial class FormPrijava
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
            label2 = new Label();
            tbKorisnickoIme = new TextBox();
            label3 = new Label();
            tbLozinka = new TextBox();
            btnPrijava = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(50, 20);
            label1.Name = "label1";
            label1.Size = new Size(283, 33);
            label1.TabIndex = 0;
            label1.Text = "HELPDESK SISTEM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 80);
            label2.Name = "label2";
            label2.Size = new Size(109, 20);
            label2.TabIndex = 1;
            label2.Text = "Korisničko ime:";
            // 
            // tbKorisnickoIme
            // 
            tbKorisnickoIme.Location = new Point(160, 77);
            tbKorisnickoIme.Name = "tbKorisnickoIme";
            tbKorisnickoIme.Size = new Size(150, 27);
            tbKorisnickoIme.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 120);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 3;
            label3.Text = "Lozinka:";
            // 
            // tbLozinka
            // 
            tbLozinka.Location = new Point(160, 117);
            tbLozinka.Name = "tbLozinka";
            tbLozinka.PasswordChar = '*';
            tbLozinka.Size = new Size(150, 27);
            tbLozinka.TabIndex = 4;
            // 
            // btnPrijava
            // 
            btnPrijava.BackColor = SystemColors.Highlight;
            btnPrijava.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrijava.Location = new Point(135, 170);
            btnPrijava.Name = "btnPrijava";
            btnPrijava.Size = new Size(120, 35);
            btnPrijava.TabIndex = 5;
            btnPrijava.Text = "Prijavi se";
            btnPrijava.UseVisualStyleBackColor = false;
            btnPrijava.Click += btnPrijava_Click;
            // 
            // FormPrijava
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 250);
            Controls.Add(btnPrijava);
            Controls.Add(tbLozinka);
            Controls.Add(label3);
            Controls.Add(tbKorisnickoIme);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormPrijava";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Helpdesk System - Prijava";
            Load += FormPrijava_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label label1;
        private Label label2;
        private TextBox tbKorisnickoIme;
        private Label label3;
        private TextBox tbLozinka;
        private Button btnPrijava;
    }
}