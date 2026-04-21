using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BusinessLayer;
using DataLayer.Models;

namespace HelpdeskSystem
{
    public partial class FormUsers : Form
    {
        private readonly UserBusiness userBusiness;
        private int selectedUserId = 0;

        public FormUsers()
        {
            InitializeComponent();
            this.userBusiness = new UserBusiness();
        }

        private void FormUsers_Load(object sender, EventArgs e)
        {
            UcitajKorisnike();
        }

        private void UcitajKorisnike()
        {
            List<User> users = userBusiness.GetAllUsers();
            dgvKorisnici.DataSource = users;

            // Sakrij ID kolonu ako želiš
            if (dgvKorisnici.Columns.Contains("IdUser"))
                dgvKorisnici.Columns["IdUser"].HeaderText = "ID";
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (Validiraj())
            {
                User user = new User
                {
                    Ime = tbIme.Text.Trim(),
                    Prezime = tbPrezime.Text.Trim(),
                    Email = tbEmail.Text.Trim(),
                    Telefon = string.IsNullOrWhiteSpace(tbTelefon.Text) ? null : tbTelefon.Text.Trim(),
                    Odeljenje = string.IsNullOrWhiteSpace(tbOdeljenje.Text) ? null : tbOdeljenje.Text.Trim()
                };

                try
                {
                    bool rezultat = userBusiness.InsertUser(user);

                    if (rezultat)
                    {
                        MessageBox.Show("Korisnik uspešno dodat!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UcitajKorisnike();
                        OcistiPolja();
                    }
                    else
                    {
                        MessageBox.Show("Greška pri dodavanju korisnika! Broj dodanih redova: 0", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"GREŠKA:\n\n{ex.Message}\n\nStack Trace:\n{ex.StackTrace}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAzuriraj_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Izaberite korisnika iz tabele!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Validiraj())
            {
                User user = new User
                {
                    IdUser = selectedUserId,
                    Ime = tbIme.Text.Trim(),
                    Prezime = tbPrezime.Text.Trim(),
                    Email = tbEmail.Text.Trim(),
                    Telefon = string.IsNullOrWhiteSpace(tbTelefon.Text) ? null : tbTelefon.Text.Trim(),
                    Odeljenje = string.IsNullOrWhiteSpace(tbOdeljenje.Text) ? null : tbOdeljenje.Text.Trim()
                };

                if (userBusiness.UpdateUser(user))
                {
                    MessageBox.Show("Korisnik uspešno ažuriran!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajKorisnike();
                    OcistiPolja();
                }
                else
                {
                    MessageBox.Show("Greška pri ažuriranju korisnika!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (selectedUserId == 0)
            {
                MessageBox.Show("Izaberite korisnika iz tabele!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete ovog korisnika?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (userBusiness.DeleteUser(selectedUserId))
                {
                    MessageBox.Show("Korisnik uspešno obrisan!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajKorisnike();
                    OcistiPolja();
                }
                else
                {
                    MessageBox.Show("Greška pri brisanju korisnika!\nMožda postoje tiketi vezani za ovog korisnika.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnOcisti_Click(object sender, EventArgs e)
        {
            OcistiPolja();
        }

        private void dgvKorisnici_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKorisnici.Rows[e.RowIndex];

                selectedUserId = Convert.ToInt32(row.Cells["IdUser"].Value);
                tbIdUser.Text = selectedUserId.ToString();
                tbIme.Text = row.Cells["Ime"].Value.ToString();
                tbPrezime.Text = row.Cells["Prezime"].Value.ToString();
                tbEmail.Text = row.Cells["Email"].Value.ToString();
                tbTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
                tbOdeljenje.Text = row.Cells["Odeljenje"].Value?.ToString() ?? "";
            }
        }

        private void btnNazad_Click(object sender, EventArgs e)
        {
            FormMeni formMeni = new FormMeni();
            formMeni.Show();
            this.Close();
        }

        private bool Validiraj()
        {
            if (string.IsNullOrWhiteSpace(tbIme.Text))
            {
                MessageBox.Show("Unesite ime korisnika!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbPrezime.Text))
            {
                MessageBox.Show("Unesite prezime korisnika!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbEmail.Text))
            {
                MessageBox.Show("Unesite email korisnika!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void OcistiPolja()
        {
            selectedUserId = 0;
            tbIdUser.Clear();
            tbIme.Clear();
            tbPrezime.Clear();
            tbEmail.Clear();
            tbTelefon.Clear();
            tbOdeljenje.Clear();
        }
    }
}