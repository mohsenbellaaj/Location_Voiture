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
    public partial class FormLocation : Form
    {
        private int idSelection = 0;
        public FormLocation()
        {
            InitializeComponent();
            ChargerDonnees();
        }
        private void ChargerDonnees()
        {
            // Charger les clients
            cmbClient.DataSource = null;
            cmbClient.DataSource = ClientADO.GetAll();
            cmbClient.DisplayMember = "NomComplet";
            cmbClient.ValueMember = "Id";

            // Charger les voitures disponibles
            cmbVoiture.DataSource = null;
            cmbVoiture.DataSource = VoitureADO.GetDisponibles();
            cmbVoiture.DisplayMember = "ToString";
            cmbVoiture.ValueMember = "Id";

            // Charger les locations
            dgvLocations.DataSource = null;
            dgvLocations.DataSource = LocationADO.GetAll();

            // Masquer certaines colonnes
            if (dgvLocations.Columns["IdVoiture"] != null)
                dgvLocations.Columns["IdVoiture"].Visible = false;
            if (dgvLocations.Columns["IdClient"] != null)
                dgvLocations.Columns["IdClient"].Visible = false;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (ValiderChamps())
            {
                Voiture v = (Voiture)cmbVoiture.SelectedItem;
                int jours = (dtpDateFin.Value - dtpDateDebut.Value).Days + 1;

                Location location = new Location
                {
                    IdClient = (int)cmbClient.SelectedValue,
                    IdVoiture = (int)cmbVoiture.SelectedValue,
                    DateDebut = dtpDateDebut.Value,
                    DateFin = dtpDateFin.Value,
                    PrixTotal = v.PrixParJour * jours,
                    Statut = cmbStatut.Text,
                    Remarques = txtRemarques.Text
                };

                if (LocationADO.Ajouter(location))
                {
                    MessageBox.Show("Location créée avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerDonnees();
                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la création!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (idSelection > 0 && ValiderChamps())
            {
                Voiture v = (Voiture)cmbVoiture.SelectedItem;
                int jours = (dtpDateFin.Value - dtpDateDebut.Value).Days + 1;

                Location location = new Location
                {
                    Id = idSelection,
                    IdClient = (int)cmbClient.SelectedValue,
                    IdVoiture = (int)cmbVoiture.SelectedValue,
                    DateDebut = dtpDateDebut.Value,
                    DateFin = dtpDateFin.Value,
                    PrixTotal = v.PrixParJour * jours,
                    Statut = cmbStatut.Text,
                    Remarques = txtRemarques.Text
                };

                if (LocationADO.Modifier(location))
                {
                    MessageBox.Show("Location modifiée avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerDonnees();
                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la modification!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnTerminer_Click(object sender, EventArgs e)
        {
            if (idSelection > 0)
            {
                DialogResult result = MessageBox.Show("Terminer cette location?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    int idVoiture = (int)dgvLocations.SelectedRows[0].Cells["IdVoiture"].Value;
                    if (LocationADO.TerminerLocation(idSelection, idVoiture))
                    {
                        MessageBox.Show("Location terminée avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ChargerDonnees();
                        ViderChamps();
                    }
                    else
                    {
                        MessageBox.Show("Erreur!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (idSelection > 0)
            {
                DialogResult result = MessageBox.Show("Supprimer cette location?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    if (LocationADO.Supprimer(idSelection))
                    {
                        MessageBox.Show("Location supprimée!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ChargerDonnees();
                        ViderChamps();
                    }
                    else
                    {
                        MessageBox.Show("Erreur!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            ViderChamps();

        }
        private void CalculerPrix(object sender, EventArgs e)
        {
            if (cmbVoiture.SelectedItem != null && dtpDateDebut.Value < dtpDateFin.Value)
            {
                Voiture v = (Voiture)cmbVoiture.SelectedItem;
                int jours = (dtpDateFin.Value - dtpDateDebut.Value).Days + 1;
                decimal prixTotal = v.PrixParJour * jours;

                lblNombreJours.Text = $"Nombre de jours: {jours}";
                txtPrixTotal.Text = $"{prixTotal:F2} DT";
            }
        }

        private void cmbVoiture_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVoiture.SelectedItem != null)
            {
                Voiture v = (Voiture)cmbVoiture.SelectedItem;
                lblPrixJour.Text = $"Prix: {v.PrixParJour:F2} DT/jour";
                CalculerPrix(null, null);
            }
        }

        private bool ValiderChamps()
        {
            if (cmbClient.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un client!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbVoiture.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner une voiture!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtpDateFin.Value <= dtpDateDebut.Value)
            {
                MessageBox.Show("La date de fin doit être après la date de début!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ViderChamps()
        {
            idSelection = 0;
            cmbClient.SelectedIndex = -1;
            cmbVoiture.SelectedIndex = -1;
            dtpDateDebut.Value = DateTime.Now;
            dtpDateFin.Value = DateTime.Now.AddDays(1);
            txtPrixTotal.Clear();
            cmbStatut.SelectedIndex = 0;
            txtRemarques.Clear();
            lblNombreJours.Text = "Nombre de jours: 1";
            lblPrixJour.Text = "Prix: 0.00 DT/jour";
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
            btnTerminer.Enabled = false;
            ChargerDonnees();
        }
    }
}
