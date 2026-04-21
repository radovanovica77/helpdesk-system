namespace HelpdeskSystem
{
    partial class FormTickets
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
            dtpDatumPrijave = new DateTimePicker();
            label9 = new Label();
            tbKategorija = new TextBox();
            label8 = new Label();
            cbPrioritet = new ComboBox();
            label7 = new Label();
            tbOpis = new TextBox();
            label6 = new Label();
            tbNaslov = new TextBox();
            label5 = new Label();
            cbStatus = new ComboBox();
            label4 = new Label();
            cbTehnicar = new ComboBox();
            label3 = new Label();
            cbKorisnik = new ComboBox();
            label2 = new Label();
            tbIdTicket = new TextBox();
            label1 = new Label();
            dgvTiketi = new DataGridView();
            btnNazad = new Button();
            groupBoxUnos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTiketi).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUnos
            // 
            groupBoxUnos.Controls.Add(btnOcisti);
            groupBoxUnos.Controls.Add(btnObrisi);
            groupBoxUnos.Controls.Add(btnAzuriraj);
            groupBoxUnos.Controls.Add(btnDodaj);
            groupBoxUnos.Controls.Add(dtpDatumPrijave);
            groupBoxUnos.Controls.Add(label9);
            groupBoxUnos.Controls.Add(tbKategorija);
            groupBoxUnos.Controls.Add(label8);
            groupBoxUnos.Controls.Add(cbPrioritet);
            groupBoxUnos.Controls.Add(label7);
            groupBoxUnos.Controls.Add(tbOpis);
            groupBoxUnos.Controls.Add(label6);
            groupBoxUnos.Controls.Add(tbNaslov);
            groupBoxUnos.Controls.Add(label5);
            groupBoxUnos.Controls.Add(cbStatus);
            groupBoxUnos.Controls.Add(label4);
            groupBoxUnos.Controls.Add(cbTehnicar);
            groupBoxUnos.Controls.Add(label3);
            groupBoxUnos.Controls.Add(cbKorisnik);
            groupBoxUnos.Controls.Add(label2);
            groupBoxUnos.Controls.Add(tbIdTicket);
            groupBoxUnos.Controls.Add(label1);
            groupBoxUnos.Location = new Point(20, 20);
            groupBoxUnos.Name = "groupBoxUnos";
            groupBoxUnos.Size = new Size(350, 550);
            groupBoxUnos.TabIndex = 0;
            groupBoxUnos.TabStop = false;
            groupBoxUnos.Text = "Unos/Ažuriranje Tiketa";
            // 
            // btnOcisti
            // 
            btnOcisti.BackColor = Color.LightGray;
            btnOcisti.Location = new Point(70, 500);
            btnOcisti.Name = "btnOcisti";
            btnOcisti.Size = new Size(200, 35);
            btnOcisti.TabIndex = 1;
            btnOcisti.Text = "🔄 Očisti";
            btnOcisti.UseVisualStyleBackColor = false;
            btnOcisti.Click += btnOcisti_Click;
            // 
            // btnObrisi
            // 
            btnObrisi.BackColor = Color.LightCoral;
            btnObrisi.Location = new Point(235, 450);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(100, 40);
            btnObrisi.TabIndex = 1;
            btnObrisi.Text = "🗑️ Obriši";
            btnObrisi.UseVisualStyleBackColor = false;
            btnObrisi.Click += btnObrisi_Click;
            // 
            // btnAzuriraj
            // 
            btnAzuriraj.BackColor = Color.FromArgb(128, 128, 255);
            btnAzuriraj.Location = new Point(125, 450);
            btnAzuriraj.Name = "btnAzuriraj";
            btnAzuriraj.Size = new Size(100, 40);
            btnAzuriraj.TabIndex = 1;
            btnAzuriraj.Text = "✏️ Ažuriraj";
            btnAzuriraj.UseVisualStyleBackColor = false;
            btnAzuriraj.Click += btnAzuriraj_Click;
            // 
            // btnDodaj
            // 
            btnDodaj.BackColor = Color.FromArgb(128, 255, 128);
            btnDodaj.Location = new Point(16, 450);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(100, 40);
            btnDodaj.TabIndex = 18;
            btnDodaj.Text = "➕ Dodaj";
            btnDodaj.UseVisualStyleBackColor = false;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // dtpDatumPrijave
            // 
            dtpDatumPrijave.Location = new Point(120, 382);
            dtpDatumPrijave.Name = "dtpDatumPrijave";
            dtpDatumPrijave.Size = new Size(200, 27);
            dtpDatumPrijave.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(15, 385);
            label9.Name = "label9";
            label9.Size = new Size(106, 20);
            label9.TabIndex = 16;
            label9.Text = "Datum prijave:";
            // 
            // tbKategorija
            // 
            tbKategorija.Location = new Point(120, 347);
            tbKategorija.Name = "tbKategorija";
            tbKategorija.Size = new Size(200, 27);
            tbKategorija.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 350);
            label8.Name = "label8";
            label8.Size = new Size(81, 20);
            label8.TabIndex = 14;
            label8.Text = "Kategorija:";
            // 
            // cbPrioritet
            // 
            cbPrioritet.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPrioritet.FormattingEnabled = true;
            cbPrioritet.Location = new Point(120, 312);
            cbPrioritet.Name = "cbPrioritet";
            cbPrioritet.Size = new Size(200, 28);
            cbPrioritet.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 315);
            label7.Name = "label7";
            label7.Size = new Size(65, 20);
            label7.TabIndex = 12;
            label7.Text = "Prioritet:";
            // 
            // tbOpis
            // 
            tbOpis.Location = new Point(120, 202);
            tbOpis.Multiline = true;
            tbOpis.Name = "tbOpis";
            tbOpis.ScrollBars = ScrollBars.Vertical;
            tbOpis.Size = new Size(200, 100);
            tbOpis.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 205);
            label6.Name = "label6";
            label6.Size = new Size(42, 20);
            label6.TabIndex = 10;
            label6.Text = "Opis:";
            // 
            // tbNaslov
            // 
            tbNaslov.Location = new Point(120, 167);
            tbNaslov.Name = "tbNaslov";
            tbNaslov.Size = new Size(200, 27);
            tbNaslov.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 170);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 8;
            label5.Text = "Naslov:";
            // 
            // cbStatus
            // 
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(120, 132);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(200, 28);
            cbStatus.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 135);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 6;
            label4.Text = "Status:";
            // 
            // cbTehnicar
            // 
            cbTehnicar.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTehnicar.FormattingEnabled = true;
            cbTehnicar.Location = new Point(120, 97);
            cbTehnicar.Name = "cbTehnicar";
            cbTehnicar.Size = new Size(200, 28);
            cbTehnicar.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 100);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 4;
            label3.Text = "Tehničar:";
            // 
            // cbKorisnik
            // 
            cbKorisnik.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKorisnik.FormattingEnabled = true;
            cbKorisnik.Location = new Point(120, 62);
            cbKorisnik.Name = "cbKorisnik";
            cbKorisnik.Size = new Size(200, 28);
            cbKorisnik.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 65);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 2;
            label2.Text = "Korisnik:";
            // 
            // tbIdTicket
            // 
            tbIdTicket.BackColor = Color.Silver;
            tbIdTicket.Location = new Point(120, 27);
            tbIdTicket.Name = "tbIdTicket";
            tbIdTicket.ReadOnly = true;
            tbIdTicket.Size = new Size(200, 27);
            tbIdTicket.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 30);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 0;
            label1.Text = "ID Tiketa:";
            // 
            // dgvTiketi
            // 
            dgvTiketi.AllowUserToAddRows = false;
            dgvTiketi.AllowUserToDeleteRows = false;
            dgvTiketi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTiketi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTiketi.Location = new Point(400, 20);
            dgvTiketi.MultiSelect = false;
            dgvTiketi.Name = "dgvTiketi";
            dgvTiketi.ReadOnly = true;
            dgvTiketi.RowHeadersWidth = 51;
            dgvTiketi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTiketi.Size = new Size(922, 550);
            dgvTiketi.TabIndex = 1;
            dgvTiketi.CellClick += dgvTiketi_CellClick;
            // 
            // btnNazad
            // 
            btnNazad.BackColor = Color.LightYellow;
            btnNazad.Location = new Point(20, 600);
            btnNazad.Name = "btnNazad";
            btnNazad.Size = new Size(150, 40);
            btnNazad.TabIndex = 2;
            btnNazad.Text = "🔙 Nazad na meni";
            btnNazad.UseVisualStyleBackColor = false;
            btnNazad.Click += btnNazad_Click;
            // 
            // FormTickets
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1405, 653);
            Controls.Add(btnNazad);
            Controls.Add(dgvTiketi);
            Controls.Add(groupBoxUnos);
            Name = "FormTickets";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Helpdesk System - Tiketi";
            Load += FormTickets_Load;
            groupBoxUnos.ResumeLayout(false);
            groupBoxUnos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTiketi).EndInit();
            ResumeLayout(false);
        }

        private GroupBox groupBoxUnos;
        private Label label3;
        private ComboBox cbKorisnik;
        private Label label2;
        private TextBox tbIdTicket;
        private Label label1;
        private TextBox tbNaslov;
        private Label label5;
        private ComboBox cbStatus;
        private Label label4;
        private ComboBox cbTehnicar;
        private Label label8;
        private ComboBox cbPrioritet;
        private Label label7;
        private TextBox tbOpis;
        private Label label6;
        private Button btnAzuriraj;
        private Button btnDodaj;
        private DateTimePicker dtpDatumPrijave;
        private Label label9;
        private TextBox tbKategorija;
        private Button btnOcisti;
        private Button btnObrisi;
        private DataGridView dgvTiketi;
        private Button btnNazad;
    }
}