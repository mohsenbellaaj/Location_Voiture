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
    public partial class FormClients : Form
    {
        private int idSelection = 0;
        public FormClients()
        {
            InitializeComponent();
        }
        private void ChargerClients()
        {
            dgvClients.DataSource = null;
            dgvClients.DataSource = ClientADO.GetAll();
        }
        private bool ValiderChamps()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text) ||
                string.IsNullOrWhiteSpace(txtCIN.Text) ||
                string.IsNullOrWhiteSpace(txtTelephone.Text) ||
                string.IsNullOrWhiteSpace(txtNumeroPermis.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires!", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void ViderChamps()
        {
            idSelection = 0;
            txtNom.Clear();
            txtPrenom.Clear();
            txtCIN.Clear();
            txtTelephone.Clear();
            txtEmail.Clear();
            txtAdresse.Clear();
            txtNumeroPermis.Clear();
            dtpDateNaissance.Value = DateTime.Now.AddYears(-25);
            btnModifier.Enabled = false;
            btnSupprimer.Enabled = false;
        }


        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dgvClients_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvClients.SelectedRows[0];
                idSelection = (int)row.Cells["Id"].Value;
                txtNom.Text = row.Cells["Nom"].Value.ToString();
                txtPrenom.Text = row.Cells["Prenom"].Value.ToString();
                txtCIN.Text = row.Cells["CIN"].Value.ToString();
                txtTelephone.Text = row.Cells["Telephone"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtAdresse.Text = row.Cells["Adresse"].Value.ToString();
                dtpDateNaissance.Value = (DateTime)row.Cells["DateNaissance"].Value;
                txtNumeroPermis.Text = row.Cells["NumeroPermis"].Value.ToString();

                btnModifier.Enabled = true;
                btnSupprimer.Enabled = true;
            }

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (ValiderChamps())
            {
                Client client = new Client
                {
                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    CIN = txtCIN.Text,
                    Telephone = txtTelephone.Text,
                    Email = txtEmail.Text,
                    Adresse = txtAdresse.Text,
                    DateNaissance = dtpDateNaissance.Value,
                    NumeroPermis = txtNumeroPermis.Text
                };

                if (ClientADO.Ajouter(client))
                {
                    MessageBox.Show("Client ajouté avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerClients();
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
                Client client = new Client
                {
                    Id = idSelection,
                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    CIN = txtCIN.Text,
                    Telephone = txtTelephone.Text,
                    Email = txtEmail.Text,
                    Adresse = txtAdresse.Text,
                    DateNaissance = dtpDateNaissance.Value,
                    NumeroPermis = txtNumeroPermis.Text
                };

                if (ClientADO.Modifier(client))
                {
                    MessageBox.Show("Client modifié avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerClients();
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
                DialogResult result = MessageBox.Show("Voulez-vous vraiment supprimer ce client?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    if (ClientADO.Supprimer(idSelection))
                    {
                        MessageBox.Show("Client supprimé avec succès!", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ChargerClients();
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

        private void FormClients_Load(object sender, EventArgs e)
        {
            dgvClients.DataSource = null;
            dgvClients.DataSource = ClientADO.GetAll();
        }
    }
}
