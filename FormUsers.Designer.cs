namespace HelpdeskSystem
{
    partial class FormUsers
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
            groupBoxUnos = new GroupBox();
            btnOcisti = new Button();
            btnObrisi = new Button();
            btnAzuriraj = new Button();
            btnDodaj = new Button();
            tbOdeljenje = new TextBox();
            tbTelefon = new TextBox();
            label6 = new Label();
            label5 = new Label();
            tbEmail = new TextBox();
            label4 = new Label();
            tbPrezime = new TextBox();
            label3 = new Label();
            tbIme = new TextBox();
            label2 = new Label();
            tbIdUser = new TextBox();
            label1 = new Label();
            dgvKorisnici = new DataGridView();
            btnNazad = new Button();
            groupBoxUnos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKorisnici).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUnos
            // 
            groupBoxUnos.Controls.Add(btnOcisti);
            groupBoxUnos.Controls.Add(btnObrisi);
            groupBoxUnos.Controls.Add(btnAzuriraj);
            groupBoxUnos.Controls.Add(btnDodaj);
            groupBoxUnos.Controls.Add(tbOdeljenje);
            groupBoxUnos.Controls.Add(tbTelefon);
            groupBoxUnos.Controls.Add(label6);
            groupBoxUnos.Controls.Add(label5);
            groupBoxUnos.Controls.Add(tbEmail);
            groupBoxUnos.Controls.Add(label4);
            groupBoxUnos.Controls.Add(tbPrezime);
            groupBoxUnos.Controls.Add(label3);
            groupBoxUnos.Controls.Add(tbIme);
            groupBoxUnos.Controls.Add(label2);
            groupBoxUnos.Controls.Add(tbIdUser);
            groupBoxUnos.Controls.Add(label1);
            groupBoxUnos.Location = new Point(20, 20);
            groupBoxUnos.Name = "groupBoxUnos";
            groupBoxUnos.Size = new Size(350, 450);
            groupBoxUnos.TabIndex = 0;
            groupBoxUnos.TabStop = false;
            groupBoxUnos.Text = "Unos/Ažuriranje Korisnika";
            // 
            // btnOcisti
            // 
            btnOcisti.BackColor = Color.LightGray;
            btnOcisti.Location = new Point(70, 350);
            btnOcisti.Name = "btnOcisti";
            btnOcisti.Size = new Size(200, 35);
            btnOcisti.TabIndex = 15;
            btnOcisti.Text = "🔄 Očisti";
            btnOcisti.UseVisualStyleBackColor = false;
            btnOcisti.Click += btnOcisti_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.BackColor = Color.LightCoral;
            btnObrisi.Location = new Point(235, 300);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(100, 40);
            btnObrisi.TabIndex = 14;
            btnObrisi.Text = "🗑️ Obriši";
            btnObrisi.UseVisualStyleBackColor = false;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnAzuriraj
            // 
            btnAzuriraj.BackColor = Color.FromArgb(128, 255, 255);
            btnAzuriraj.Location = new Point(125, 300);
            btnAzuriraj.Name = "btnAzuriraj";
            btnAzuriraj.Size = new Size(100, 40);
            btnAzuriraj.TabIndex = 13;
            btnAzuriraj.Text = "✏️ Ažuriraj";
            btnAzuriraj.UseVisualStyleBackColor = false;
            btnAzuriraj.Click += btnAzuriraj_Click;
            // 
            // btnDodaj
            // 
            btnDodaj.BackColor = Color.FromArgb(128, 255, 128);
            btnDodaj.Location = new Point(15, 300);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(100, 40);
            btnDodaj.TabIndex = 12;
            btnDodaj.Text = "➕ Dodaj";
            btnDodaj.UseVisualStyleBackColor = false;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // tbOdeljenje
            // 
            tbOdeljenje.Location = new Point(120, 202);
            tbOdeljenje.Name = "tbOdeljenje";
            tbOdeljenje.Size = new Size(200, 27);
            tbOdeljenje.TabIndex = 11;
            // 
            // tbTelefon
            // 
            tbTelefon.Location = new Point(120, 167);
            tbTelefon.Name = "tbTelefon";
            tbTelefon.Size = new Size(200, 27);
            tbTelefon.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 205);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 9;
            label6.Text = "Odeljenje:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 170);
            label5.Name = "label5";
            label5.Size = new Size(61, 20);
            label5.TabIndex = 8;
            label5.Text = "Telefon:";
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(120, 132);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(200, 27);
            tbEmail.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 135);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 6;
            label4.Text = "Email:";
            // 
            // tbPrezime
            // 
            tbPrezime.Location = new Point(120, 97);
            tbPrezime.Name = "tbPrezime";
            tbPrezime.Size = new Size(200, 27);
            tbPrezime.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 100);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 4;
            label3.Text = "Prezime:";
            // 
            // tbIme
            // 
            tbIme.Location = new Point(120, 62);
            tbIme.Name = "tbIme";
            tbIme.Size = new Size(200, 27);
            tbIme.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 65);
            label2.Name = "label2";
            label2.Size = new Size(37, 20);
            label2.TabIndex = 2;
            label2.Text = "Ime:";
            // 
            // tbIdUser
            // 
            tbIdUser.BackColor = Color.FromArgb(224, 224, 224);
            tbIdUser.Location = new Point(120, 27);
            tbIdUser.Name = "tbIdUser";
            tbIdUser.ReadOnly = true;
            tbIdUser.Size = new Size(200, 27);
            tbIdUser.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 30);
            label1.Name = "label1";
            label1.Size = new Size(27, 20);
            label1.TabIndex = 0;
            label1.Text = "ID:";
            // 
            // dgvKorisnici
            // 
            dgvKorisnici.AllowUserToAddRows = false;
            dgvKorisnici.AllowUserToDeleteRows = false;
            dgvKorisnici.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKorisnici.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKorisnici.Location = new Point(400, 20);
            dgvKorisnici.MultiSelect = false;
            dgvKorisnici.Name = "dgvKorisnici";
            dgvKorisnici.ReadOnly = true;
            dgvKorisnici.RowHeadersWidth = 51;
            dgvKorisnici.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKorisnici.Size = new Size(951, 450);
            dgvKorisnici.TabIndex = 1;
            dgvKorisnici.CellClick += dgvKorisnici_CellClick;
            // 
            // btnNazad
            // 
            btnNazad.BackColor = Color.LightYellow;
            btnNazad.Location = new Point(20, 500);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(150, 40);
            btnNazad.TabIndex = 2;
            btnNazad.Text = "🔙 Nazad na Meni";
            btnNazad.UseVisualStyleBackColor = false;
            btnNazad.Click += btnNazad_Click;
            // 
            // FormUsers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1412, 553);
            Controls.Add(btnNazad);
            Controls.Add(dgvKorisnici);
            Controls.Add(groupBoxUnos);
            Name = "FormUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Helpdesk System - Korisnici";
            Load += FormUsers_Load;
            groupBoxUnos.ResumeLayout(false);
            groupBoxUnos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKorisnici).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxUnos;
        private Label label2;
        private TextBox tbIdUser;
        private Label label1;
        private TextBox tbOdeljenje;
        private TextBox tbTelefon;
        private Label label6;
        private Label label5;
        private TextBox tbEmail;
        private Label label4;
        private TextBox tbPrezime;
        private Label label3;
        private TextBox tbIme;
        private Button btnOcisti;
        private Button btnObrisi;
        private Button btnAzuriraj;
        private Button btnDodaj;
        private DataGridView dgvKorisnici;
        private Button btnNazad;
    }
}