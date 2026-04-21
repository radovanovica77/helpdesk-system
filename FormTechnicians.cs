using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BusinessLayer;
using DataLayer.Models;

namespace HelpdeskSystem
{
    public partial class FormTechnicians : Form
    {
        private readonly TechnicianBusiness technicianBusiness;
        private int selectedTechnicianId = 0;

        public FormTechnicians()
        {
            InitializeComponent();
            this.technicianBusiness = new TechnicianBusiness();
        }

        private void FormTechnicians_Load(object sender, EventArgs e)
        {
            UcitajTehnicare();
        }

        private void UcitajTehnicare()
        {
            List<Technician> technicians = technicianBusiness.GetAllTechnicians();
            dgvTehnicari.DataSource = technicians;

            if (dgvTehnicari.Columns.Contains("IdTechnician"))
                dgvTehnicari.Columns["IdTechnician"].HeaderText = "ID";
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (Validiraj())
            {
                Technician technician = new Technician
                {
                    Ime = tbIme.Text,
                    Prezime = tbPrezime.Text,
                    Email = tbEmail.Text,
                    Telefon = tbTelefon.Text,
                    Specijalizacija = tbSpecijalizacija.Text,
                    Aktivan = chkAktivan.Checked
                };

                if (technicianBusiness.InsertTechnician(technician))
                {
                    MessageBox.Show("Tehničar uspešno dodat!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajTehnicare();
                    OcistiPolja();
                }
                else
                {
                    MessageBox.Show("Greška pri dodavanju tehničara!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAzuriraj_Click(object sender, EventArgs e)
        {
            if (selectedTechnicianId == 0)
            {
                MessageBox.Show("Izaberite tehničara iz tabele!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Validiraj())
            {
                Technician technician = new Technician
                {
                    IdTechnician = selectedTechnicianId,
                    Ime = tbIme.Text,
                    Prezime = tbPrezime.Text,
                    Email = tbEmail.Text,
                    Telefon = tbTelefon.Text,
                    Specijalizacija = tbSpecijalizacija.Text,
                    Aktivan = chkAktivan.Checked
                };

                if (technicianBusiness.UpdateTechnician(technician))
                {
                    MessageBox.Show("Tehničar uspešno ažuriran!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajTehnicare();
                    OcistiPolja();
                }
                else
                {
                    MessageBox.Show("Greška pri ažuriranju tehničara!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (selectedTechnicianId == 0)
            {
                MessageBox.Show("Izaberite tehničara iz tabele!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete ovog tehničara?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (technicianBusiness.DeleteTechnician(selectedTechnicianId))
                {
                    MessageBox.Show("Tehničar uspešno obrisan!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajTehnicare();
                    OcistiPolja();
                }
                else
                {
                    MessageBox.Show("Greška pri brisanju tehničara!\nMožda postoje tiketi dodeljeni ovom tehničaru.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnOcisti_Click(object sender, EventArgs e)
        {
            OcistiPolja();
        }

        private void dgvTehnicari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTehnicari.Rows[e.RowIndex];

                selectedTechnicianId = Convert.ToInt32(row.Cells["IdTechnician"].Value);
                tbIdTechnician.Text = selectedTechnicianId.ToString();
                tbIme.Text = row.Cells["Ime"].Value.ToString();
                tbPrezime.Text = row.Cells["Prezime"].Value.ToString();
                tbEmail.Text = row.Cells["Email"].Value.ToString();
                tbTelefon.Text = row.Cells["Telefon"].Value?.ToString() ?? "";
                tbSpecijalizacija.Text = row.Cells["Specijalizacija"].Value?.ToString() ?? "";
                chkAktivan.Checked = Convert.ToBoolean(row.Cells["Aktivan"].Value);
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
                MessageBox.Show("Unesite ime tehničara!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbPrezime.Text))
            {
                MessageBox.Show("Unesite prezime tehničara!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbEmail.Text))
            {
                MessageBox.Show("Unesite email tehničara!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void OcistiPolja()
        {
            selectedTechnicianId = 0;
            tbIdTechnician.Clear();
            tbIme.Clear();
            tbPrezime.Clear();
            tbEmail.Clear();
            tbTelefon.Clear();
            tbSpecijalizacija.Clear();
            chkAktivan.Checked = true;
        }

        
            

        
    }
}