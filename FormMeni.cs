using System;
using System.Windows.Forms;

namespace HelpdeskSystem
{
    public partial class FormMeni : Form
    {
        public FormMeni()
        {
            InitializeComponent();
        }

        private void btnTiketi_Click(object sender, EventArgs e)
        {
            FormTickets formTickets = new FormTickets();
            formTickets.Show();
            this.Hide();
        }

        private void btnKorisnici_Click(object sender, EventArgs e)
        {
            FormUsers formUsers = new FormUsers();
            formUsers.Show();
            this.Hide();
        }

        private void btnTehnicari_Click(object sender, EventArgs e)
        {
            FormTechnicians formTechnicians = new FormTechnicians();
            formTechnicians.Show();
            this.Hide();
        }

        private void btnOdjava_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Da li ste sigurni da želite da se odjavite?",
                "Potvrda odjave",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                FormPrijava formPrijava = new FormPrijava();
                formPrijava.Show();
                this.Close();
            }
        }
    }
}