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
    public partial class FormVoitures : Form
    {
        private int idSelection = 0;
        public FormVoitures()
        {
            InitializeComponent();
        }
        private void ChargerVoitures()
        {
            dgvVoitures.DataSource = null;
            dgvVoitures.DataSource = VoitureADO.GetAll();
        }
        private bool ValiderChamps()
        {
            if (string.IsNullOrWhiteSpace(txtMatricule.Text) ||
                string.IsNullOrWhiteSpace(txtMarque.Text) ||
                string.IsNullOrWhiteSpace(txtModele.Text) ||
                string.IsNullOrWhiteSpace(txtAnnee.Text) ||
                string.IsNullOrWhiteSpace(txtPrix.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtAnnee.Text, out int annee) || annee < 1900 || annee > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Année invalide!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrix.Text, out decimal prix) || prix <= 0)
            {
                MessageBox.Show("Prix invalide!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtKilometrage.Text, out int km) || km < 0)
            {
                MessageBox.Show("Kilométrage invalide!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void ViderChamps()
        {
            idSelection = 0;
            txtMatricule.Clear();
            txtMarque.Clear();
            txtModele.Clear();
            txtAnnee.Clear();
            txtPrix.Clear();
            txtCouleur.Clear();
            txtKilometrage.Clear();
            chkDisponible.Checked = true;
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (ValiderChamps())
            {
                Voiture voiture = new Voiture
                {
                    Matricule = txtMatricule.Text,
                    Marque = txtMarque.Text,
                    Modele = txtModele.Text,
                    Annee = int.Parse(txtAnnee.Text),
                    PrixParJour = decimal.Parse(txtPrix.Text),
                    Couleur = txtCouleur.Text,
                    Kilometrage = int.Parse(txtKilometrage.Text),
                    Disponible = chkDisponible.Checked
                };

                if (VoitureADO.Ajouter(voiture))
                {
                    MessageBox.Show("Voiture ajoutée avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerVoitures();
                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Erreur lors de l'ajout!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }



        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (idSelection > 0 && ValiderChamps())
            {
                Voiture voiture = new Voiture
                {
                    Id = idSelection,
                    Matricule = txtMatricule.Text,
                    Marque = txtMarque.Text,
                    Modele = txtModele.Text,
                    Annee = int.Parse(txtAnnee.Text),
                    PrixParJour = decimal.Parse(txtPrix.Text),
                    Couleur = txtCouleur.Text,
                    Kilometrage = int.Parse(txtKilometrage.Text),
                    Disponible = chkDisponible.Checked
                };

                if (VoitureADO.Modifier(voiture))
                {
                    MessageBox.Show("Voiture modifiée avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerVoitures();
                    ViderChamps();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la modification!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (idSelection > 0)
            {
                DialogResult result = MessageBox.Show("Voulez-vous vraiment supprimer cette voiture?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    if (VoitureADO.Supprimer(idSelection))
                    {
                        MessageBox.Show("Voiture supprimée avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ChargerVoitures();
                        ViderChamps();
                    }
                    else
                    {
                        MessageBox.Show("Erreur lors de la suppression!", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            ViderChamps();

        }

        private void dgvVoitures_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVoitures.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvVoitures.SelectedRows[0];
                idSelection = (int)row.Cells["Id"].Value;
                txtMatricule.Text = row.Cells["Matricule"].Value.ToString();
                txtMarque.Text = row.Cells["Marque"].Value.ToString();
                txtModele.Text = row.Cells["Modele"].Value.ToString();
                txtAnnee.Text = row.Cells["Annee"].Value.ToString();
                txtPrix.Text = row.Cells["PrixParJour"].Value.ToString();
                txtCouleur.Text = row.Cells["Couleur"].Value.ToString();
                txtKilometrage.Text = row.Cells["Kilometrage"].Value.ToString();
                chkDisponible.Checked = (bool)row.Cells["Disponible"].Value;

                btnModifier.Enabled = true;
                btnSupprimer.Enabled = true;
            }

        }

        private void FormVoitures_Load(object sender, EventArgs e)
        {
            ChargerVoitures();

        }
    }
}
