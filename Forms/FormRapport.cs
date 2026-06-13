using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using locationvoituree.ADO;
using locationvoituree.Entities;

namespace locationvoituree.Forms
{
    public partial class FormRapport : Form
    {
        public FormRapport()
        {
            InitializeComponent();
            ChargerRapport();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void ChargerRapport()
        {
            // Charger les voitures
            List<Voiture> voitures = VoitureADO.GetAll();
            dgvVoitures.DataSource = null;
            dgvVoitures.DataSource = voitures;

            // Masquer colonnes inutiles
            if (dgvVoitures.Columns["Id"] != null)
                dgvVoitures.Columns["Id"].Visible = false;

            // Statistiques voitures
            int totalVoitures = voitures.Count;
            int disponibles = voitures.FindAll(v => v.Disponible).Count;
            int louees = totalVoitures - disponibles;

            lblTotalVoitures.Text = $"Total Voitures\n{totalVoitures}";
            lblVoituresDisponibles.Text = $"Disponibles\n{disponibles}";
            lblVoituresLouees.Text = $"Louées\n{louees}";

            // Charger les clients
            List<Client> clients = ClientADO.GetAll();
            dgvClients.DataSource = null;
            dgvClients.DataSource = clients;

            // Masquer colonnes inutiles
            if (dgvClients.Columns["Id"] != null)
                dgvClients.Columns["Id"].Visible = false;
            if (dgvClients.Columns["NomComplet"] != null)
                dgvClients.Columns["NomComplet"].Visible = false;

            lblTotalClients.Text = $"Total Clients\n{clients.Count}";

            // Charger les locations en cours
            List<Location> locationsEnCours = LocationADO.GetLocationsEnCours();
            dgvLocationsEnCours.DataSource = null;
            dgvLocationsEnCours.DataSource = locationsEnCours;

            // Masquer colonnes inutiles
            if (dgvLocationsEnCours.Columns["IdVoiture"] != null)
                dgvLocationsEnCours.Columns["IdVoiture"].Visible = false;
            if (dgvLocationsEnCours.Columns["IdClient"] != null)
                dgvLocationsEnCours.Columns["IdClient"].Visible = false;

            // Calculer statistiques locations
            List<Location> toutesLocations = LocationADO.GetAll();
            decimal revenuTotal = 0;
            foreach (Location loc in toutesLocations)
            {
                if (loc.Statut == "Terminée")
                    revenuTotal += loc.PrixTotal;
            }

            lblTotalLocations.Text = $"Locations\n{toutesLocations.Count}";
            lblRevenuTotal.Text = $"Revenus\n{revenuTotal:F2} DT";
        }


        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerRapport();
        }

        private void FormRapport_Load(object sender, EventArgs e)
        {

        }

        private void lblVoituresLouees_Click(object sender, EventArgs e)
        {

        }

        private void lblVoituresDisponibles_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
