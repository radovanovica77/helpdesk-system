namespace HelpdeskSystem
{
    partial class FormTechnicians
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
            groupBoxUnos = new GroupBox();
            btnOcisti = new Button();
            btnObrisi = new Button();
            btnAzuriraj = new Button();
            btnDodaj = new Button();
            chkAktivan = new CheckBox();
            tbSpecijalizacija = new TextBox();
            tbTelefon = new TextBox();
            tbEmail = new TextBox();
            tbPrezime = new TextBox();
            tbIme = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            tbIdTechnician = new TextBox();
            label1 = new Label();
            dgvTehnicari = new DataGridView();
            btnNazad = new Button();
            groupBoxUnos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTehnicari).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUnos
            // 
            groupBoxUnos.Controls.Add(btnOcisti);
            groupBoxUnos.Controls.Add(btnObrisi);
            groupBoxUnos.Controls.Add(btnAzuriraj);
            groupBoxUnos.Controls.Add(btnDodaj);
            groupBoxUnos.Controls.Add(chkAktivan);
            groupBoxUnos.Controls.Add(tbSpecijalizacija);
            groupBoxUnos.Controls.Add(tbTelefon);
            groupBoxUnos.Controls.Add(tbEmail);
            groupBoxUnos.Controls.Add(tbPrezime);
            groupBoxUnos.Controls.Add(tbIme);
            groupBoxUnos.Controls.Add(label7);
            groupBoxUnos.Controls.Add(label6);
            groupBoxUnos.Controls.Add(label5);
            groupBoxUnos.Controls.Add(label4);
            groupBoxUnos.Controls.Add(label3);
            groupBoxUnos.Controls.Add(label2);
            groupBoxUnos.Controls.Add(tbIdTechnician);
            groupBoxUnos.Controls.Add(label1);
            groupBoxUnos.Location = new Point(20, 20);
            groupBoxUnos.Name = "groupBoxUnos";
            groupBoxUnos.Size = new Size(350, 500);
            groupBoxUnos.TabIndex = 0;
            groupBoxUnos.TabStop = false;
            groupBoxUnos.Text = "Unos/Ažuriranje Tehničara";
            // 
            // btnOcisti
            // 
            btnOcisti.BackColor = Color.LightGray;
            btnOcisti.Location = new Point(70, 400);
            btnOcisti.Name = "btnOcisti";
            btnOcisti.Size = new Size(200, 35);
            btnOcisti.TabIndex = 17;
            btnOcisti.Text = "🔄 Očisti";
            btnOcisti.UseVisualStyleBackColor = false;
            btnOcisti.Click += btnOcisti_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.BackColor = Color.LightCoral;
            btnObrisi.Location = new Point(235, 350);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(100, 40);
            btnObrisi.TabIndex = 16;
            btnObrisi.Text = "🗑️ Obriši";
            btnObrisi.UseVisualStyleBackColor = false;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnAzuriraj
            // 
            btnAzuriraj.BackColor = Color.LightBlue;
            btnAzuriraj.Location = new Point(125, 350);
            btnAzuriraj.Name = "btnAzuriraj";
            btnAzuriraj.Size = new Size(100, 40);
            btnAzuriraj.TabIndex = 15;
            btnAzuriraj.Text = "✏️ Ažuriraj";
            btnAzuriraj.UseVisualStyleBackColor = false;
            btnAzuriraj.Click += btnAzuriraj_Click;
            // 
            // btnDodaj
            // 
            btnDodaj.BackColor = Color.LightGreen;
            btnDodaj.Location = new Point(15, 350);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(100, 40);
            btnDodaj.TabIndex = 14;
            btnDodaj.Text = "➕ Dodaj";
            btnDodaj.UseVisualStyleBackColor = false;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // chkAktivan
            // 
            chkAktivan.AutoSize = true;
            chkAktivan.Checked = true;
            chkAktivan.CheckState = CheckState.Checked;
            chkAktivan.Location = new Point(120, 237);
            chkAktivan.Name = "chkAktivan";
            chkAktivan.Size = new Size(80, 24);
            chkAktivan.TabIndex = 13;
            chkAktivan.Text = "Aktivan";
            chkAktivan.UseVisualStyleBackColor = true;
            // 
            // tbSpecijalizacija
            // 
            tbSpecijalizacija.Location = new Point(120, 202);
            tbSpecijalizacija.Name = "tbSpecijalizacija";
            tbSpecijalizacija.Size = new Size(200, 27);
            tbSpecijalizacija.TabIndex = 12;
            // 
            // tbTelefon
            // 
            tbTelefon.Location = new Point(120, 167);
            tbTelefon.Name = "tbTelefon";
            tbTelefon.Size = new Size(200, 27);
            tbTelefon.TabIndex = 11;
            // 
            // tbEmail
            // 
            tbEmail.Location = new Point(120, 132);
            tbEmail.Name = "tbEmail";
            tbEmail.Size = new Size(200, 27);
            tbEmail.TabIndex = 10;
            // 
            // tbPrezime
            // 
            tbPrezime.Location = new Point(120, 97);
            tbPrezime.Name = "tbPrezime";
            tbPrezime.Size = new Size(200, 27);
            tbPrezime.TabIndex = 9;
            // 
            // tbIme
            // 
            tbIme.Location = new Point(120, 62);
            tbIme.Name = "tbIme";
            tbIme.Size = new Size(200, 27);
            tbIme.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 240);
            label7.Name = "label7";
            label7.Size = new Size(52, 20);
            label7.TabIndex = 7;
            label7.Text = "Status:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 205);
            label6.Name = "label6";
            label6.Size = new Size(106, 20);
            label6.TabIndex = 6;
            label6.Text = "Specijalizacija:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 170);
            label5.Name = "label5";
            label5.Size = new Size(61, 20);
            label5.TabIndex = 5;
            label5.Text = "Telefon:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 135);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 4;
            label4.Text = "Email:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 100);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 3;
            label3.Text = "Prezime:";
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
            // tbIdTechnician
            // 
            tbIdTechnician.BackColor = Color.LightGray;
            tbIdTechnician.Location = new Point(120, 27);
            tbIdTechnician.Name = "tbIdTechnician";
            tbIdTechnician.ReadOnly = true;
            tbIdTechnician.Size = new Size(200, 27);
            tbIdTechnician.TabIndex = 1;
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
            // dgvTehnicari
            // 
            dgvTehnicari.AllowUserToAddRows = false;
            dgvTehnicari.AllowUserToDeleteRows = false;
            dgvTehnicari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTehnicari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTehnicari.Location = new Point(400, 20);
            dgvTehnicari.MultiSelect = false;
            dgvTehnicari.Name = "dgvTehnicari";
            dgvTehnicari.ReadOnly = true;
            dgvTehnicari.RowHeadersWidth = 51;
            dgvTehnicari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTehnicari.Size = new Size(812, 500);
            dgvTehnicari.TabIndex = 1;
            dgvTehnicari.CellClick += dgvTehnicari_CellClick;
            // 
            // btnNazad
            // 
            btnNazad.BackColor = Color.LightYellow;
            btnNazad.Location = new Point(20, 526);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(148, 31);
            btnNazad.TabIndex = 2;
            btnNazad.Text = " 🔙 Nazad na meni";
            btnNazad.UseVisualStyleBackColor = false;
            btnNazad.Click += btnNazad_Click;
            // 
            // FormTechnicians
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 571);
            Controls.Add(btnNazad);
            Controls.Add(dgvTehnicari);
            Controls.Add(groupBoxUnos);
            Name = "FormTechnicians";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Helpdesk System - Tehničari";
            Load += FormTechnicians_Load;
            groupBoxUnos.ResumeLayout(false);
            groupBoxUnos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTehnicari).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUnos;
        private Label label1;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox tbIdTechnician;
        private CheckBox chkAktivan;
        private TextBox tbSpecijalizacija;
        private TextBox tbTelefon;
        private TextBox tbEmail;
        private TextBox tbPrezime;
        private TextBox tbIme;
        private Button btnOcisti;
        private Button btnObrisi;
        private Button btnAzuriraj;
        private Button btnDodaj;
        private DataGridView dgvTehnicari;
        private Button btnNazad;
    }
}