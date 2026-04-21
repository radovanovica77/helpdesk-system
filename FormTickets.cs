using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BusinessLayer;
using DataLayer.Models;

namespace HelpdeskSystem
{
    public partial class FormTickets : Form
    {
        private readonly TicketBusiness ticketBusiness;
        private readonly UserBusiness userBusiness;
        private readonly TechnicianBusiness technicianBusiness;
        private readonly StatusBusiness statusBusiness;

        private int selectedTicketId = 0;
        private string stariStatus = "";

        public FormTickets()
        {
            InitializeComponent();
            this.ticketBusiness = new TicketBusiness();
            this.userBusiness = new UserBusiness();
            this.technicianBusiness = new TechnicianBusiness();
            this.statusBusiness = new StatusBusiness();
        }

        private void FormTickets_Load(object sender, EventArgs e)
        {
            UcitajTikete();
            PopuniComboBoxove();
            PopuniPrioritet();
        }

        private void UcitajTikete()
        {
            List<Ticket> tickets = ticketBusiness.GetAllTickets();
            dgvTiketi.DataSource = tickets;

            // Sakrij nepotrebne kolone
            if (dgvTiketi.Columns.Contains("IdUser"))
                dgvTiketi.Columns["IdUser"].Visible = false;
            if (dgvTiketi.Columns.Contains("IdTechnician"))
                dgvTiketi.Columns["IdTechnician"].Visible = false;
            if (dgvTiketi.Columns.Contains("IdStatus"))
                dgvTiketi.Columns["IdStatus"].Visible = false;
        }

        private void PopuniComboBoxove()
        {
            // Korisnici
            List<User> users = userBusiness.GetAllUsers();
            cbKorisnik.DataSource = users;
            cbKorisnik.DisplayMember = "PunoIme";
            cbKorisnik.ValueMember = "IdUser";

            // Tehničari
            List<Technician> technicians = technicianBusiness.GetActiveTechnicians();
            // Dodaj "Nedodeljen" opciju
            technicians.Insert(0, new Technician { IdTechnician = 0, Ime = "Nedodeljen", Prezime = "" });
            cbTehnicar.DataSource = technicians;
            cbTehnicar.DisplayMember = "PunoIme";
            cbTehnicar.ValueMember = "IdTechnician";

            // Statusi
            List<Status> statuses = statusBusiness.GetAllStatuses();
            cbStatus.DataSource = statuses;
            cbStatus.DisplayMember = "NazivStatusa";
            cbStatus.ValueMember = "IdStatus";
        }

        private void PopuniPrioritet()
        {
            cbPrioritet.Items.Clear();
            cbPrioritet.Items.Add("Low");
            cbPrioritet.Items.Add("Medium");
            cbPrioritet.Items.Add("High");
            cbPrioritet.Items.Add("Critical");
            cbPrioritet.SelectedIndex = 1; // Default: Medium
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (Validiraj())
            {
                Ticket ticket = new Ticket
                {
                    IdUser = (int)cbKorisnik.SelectedValue,
                    IdTechnician = (int)cbTehnicar.SelectedValue == 0 ? null : (int)cbTehnicar.SelectedValue,
                    IdStatus = (int)cbStatus.SelectedValue,
                    Naslov = tbNaslov.Text,
                    Opis = tbOpis.Text,
                    Prioritet = cbPrioritet.SelectedItem.ToString(),
                    DatumPrijave = dtpDatumPrijave.Value,
                    Kategorija = tbKategorija.Text
                };

                if (ticketBusiness.InsertTicket(ticket))
                {
                    MessageBox.Show("Tiket uspešno dodat!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajTikete();
                    OcistiPolja();
                }
                else
                {
                    MessageBox.Show("Greška pri dodavanju tiketa!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAzuriraj_Click(object sender, EventArgs e)
        {
            if (selectedTicketId == 0)
            {
                MessageBox.Show("Izaberite tiket iz tabele!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Validiraj())
            {
                Ticket ticket = new Ticket
                {
                    IdTicket = selectedTicketId,
                    IdUser = (int)cbKorisnik.SelectedValue,
                    IdTechnician = (int)cbTehnicar.SelectedValue == 0 ? null : (int)cbTehnicar.SelectedValue,
                    IdStatus = (int)cbStatus.SelectedValue,
                    Naslov = tbNaslov.Text,
                    Opis = tbOpis.Text,
                    Prioritet = cbPrioritet.SelectedItem.ToString(),
                    Kategorija = tbKategorija.Text,
                    DatumZatvaranja = cbStatus.Text == "Closed" || cbStatus.Text == "Resolved" ? DateTime.Now : null
                };

                string noviStatus = cbStatus.Text;

                if (ticketBusiness.UpdateTicket(ticket, stariStatus, noviStatus, "Admin"))
                {
                    MessageBox.Show("Tiket uspešno ažuriran!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajTikete();
                    OcistiPolja();
                }
                else
                {
                    MessageBox.Show("Greška pri ažuriranju tiketa!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (selectedTicketId == 0)
            {
                MessageBox.Show("Izaberite tiket iz tabele!", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete ovaj tiket?",
                "Potvrda brisanja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (ticketBusiness.DeleteTicket(selectedTicketId))
                {
                    MessageBox.Show("Tiket uspešno obrisan!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajTikete();
                    OcistiPolja();
                }
                else
                {
                    MessageBox.Show("Greška pri brisanju tiketa!", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnOcisti_Click(object sender, EventArgs e)
        {
            OcistiPolja();
        }

        private void dgvTiketi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTiketi.Rows[e.RowIndex];

                selectedTicketId = Convert.ToInt32(row.Cells["IdTicket"].Value);
                tbIdTicket.Text = selectedTicketId.ToString();
                cbKorisnik.SelectedValue = Convert.ToInt32(row.Cells["IdUser"].Value);

                if (row.Cells["IdTechnician"].Value != DBNull.Value && row.Cells["IdTechnician"].Value != null)
                    cbTehnicar.SelectedValue = Convert.ToInt32(row.Cells["IdTechnician"].Value);
                else
                    cbTehnicar.SelectedValue = 0;

                cbStatus.SelectedValue = Convert.ToInt32(row.Cells["IdStatus"].Value);
                stariStatus = row.Cells["NazivStatusa"].Value.ToString();

                tbNaslov.Text = row.Cells["Naslov"].Value.ToString();
                tbOpis.Text = row.Cells["Opis"].Value.ToString();
                cbPrioritet.SelectedItem = row.Cells["Prioritet"].Value.ToString();
                dtpDatumPrijave.Value = Convert.ToDateTime(row.Cells["DatumPrijave"].Value);
                tbKategorija.Text = row.Cells["Kategorija"].Value?.ToString() ?? "";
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
            if (cbKorisnik.SelectedIndex == -1)
            {
                MessageBox.Show("Izaberite korisnika!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbNaslov.Text))
            {
                MessageBox.Show("Unesite naslov tiketa!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbOpis.Text))
            {
                MessageBox.Show("Unesite opis tiketa!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cbPrioritet.SelectedIndex == -1)
            {
                MessageBox.Show("Izaberite prioritet!", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void OcistiPolja()
        {
            selectedTicketId = 0;
            tbIdTicket.Clear();
            cbKorisnik.SelectedIndex = -1;
            cbTehnicar.SelectedValue = 0;
            cbStatus.SelectedIndex = 0;
            tbNaslov.Clear();
            tbOpis.Clear();
            cbPrioritet.SelectedIndex = 1;
            tbKategorija.Clear();
            dtpDatumPrijave.Value = DateTime.Now;
            stariStatus = "";
        }

        
    }
}