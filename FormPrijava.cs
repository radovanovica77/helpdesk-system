using System;
using System.Windows.Forms;

namespace HelpdeskSystem
{
    public partial class FormPrijava : Form
    {
        public FormPrijava()
        {
            InitializeComponent();
        }

        private void FormPrijava_Load(object sender, EventArgs e)
        {
            try
            {
                bool konekcija = DataLayer.DatabaseTest.TestConnection();

                if (konekcija)
                {
                    this.Text = "Prijava - Konekcija OK ✅";
                }
                else
                {
                    this.Text = "Prijava - Konekcija FAILED ❌";
                    MessageBox.Show("Nije moguće povezati se sa bazom!\n\nProveri:\n1. Da li SQL Server radi\n2. Connection string u Constants.cs",
                        "Greška konekcije", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška:\n{ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrijava_Click(object sender, EventArgs e)
        {
            // Jednostavna provera (u real-world bi bila baza!)
            if (tbKorisnickoIme.Text == "admin" && tbLozinka.Text == "admin123")
            {
                // Prijava uspešna
                FormMeni formMeni = new FormMeni();
                formMeni.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Pogrešno korisničko ime ili lozinka!",
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}