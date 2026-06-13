using locationvoituree.Forms;

namespace locationvoituree
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }


        private void ajouteClientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormVoitures form = new FormVoitures();
            form.ShowDialog();





        }

        private void btnVoitures_Click(object sender, EventArgs e)
        {
            FormVoitures form = new FormVoitures();
            form.ShowDialog();

        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            FormClients form = new FormClients();
            form.ShowDialog();

        }

        private void btnLocations_Click(object sender, EventArgs e)
        {
            FormLocation form = new FormLocation();
            form.ShowDialog();

        }

        private void btnRapport_Click(object sender, EventArgs e)
        {
            FormRapport form = new FormRapport();
            form.ShowDialog();

        }

        private void ajouteClientsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormClients form = new FormClients();
            form.ShowDialog();

        }

        private void locationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLocation form = new FormLocation();
            form.ShowDialog();

        }

        private void rapportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRapport form = new FormRapport();
            form.ShowDialog();
        }
    }
}
