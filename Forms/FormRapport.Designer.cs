namespace locationvoituree.Forms
{
    partial class FormRapport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel1 = new Panel();
            panel7 = new Panel();
            lblRevenuTotal = new Label();
            panel6 = new Panel();
            lblTotalLocations = new Label();
            panel5 = new Panel();
            lblTotalClients = new Label();
            panel4 = new Panel();
            lblVoituresLouees = new Label();
            panel3 = new Panel();
            lblVoituresDisponibles = new Label();
            panel2 = new Panel();
            lblTotalVoitures = new Label();
            label2 = new Label();
            btnActualiser = new Button();
            dgvVoitures = new DataGridView();
            dgvClients = new DataGridView();
            dgvLocationsEnCours = new DataGridView();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            panel1.SuspendLayout();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVoitures).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLocationsEnCours).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Gray;
            label1.Location = new Point(583, 33);
            label1.Name = "label1";
            label1.Size = new Size(208, 27);
            label1.TabIndex = 0;
            label1.Text = "Rapport Génerale";
            // 
            // panel1
            // 
            panel1.Controls.Add(panel7);
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(26, 84);
            panel1.Name = "panel1";
            panel1.Size = new Size(1351, 175);
            panel1.TabIndex = 1;
            // 
            // panel7
            // 
            panel7.BackColor = Color.White;
            panel7.Controls.Add(lblRevenuTotal);
            panel7.Location = new Point(1150, 71);
            panel7.Name = "panel7";
            panel7.Size = new Size(136, 76);
            panel7.TabIndex = 2;
            // 
            // lblRevenuTotal
            // 
            lblRevenuTotal.AutoSize = true;
            lblRevenuTotal.Location = new Point(32, 25);
            lblRevenuTotal.Name = "lblRevenuTotal";
            lblRevenuTotal.Size = new Size(71, 20);
            lblRevenuTotal.TabIndex = 5;
            lblRevenuTotal.Text = "Revenues";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(128, 128, 255);
            panel6.Controls.Add(lblTotalLocations);
            panel6.Location = new Point(918, 71);
            panel6.Name = "panel6";
            panel6.Size = new Size(136, 76);
            panel6.TabIndex = 2;
            // 
            // lblTotalLocations
            // 
            lblTotalLocations.AutoSize = true;
            lblTotalLocations.Location = new Point(34, 25);
            lblTotalLocations.Name = "lblTotalLocations";
            lblTotalLocations.Size = new Size(66, 20);
            lblTotalLocations.TabIndex = 4;
            lblTotalLocations.Text = "Location";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(255, 128, 255);
            panel5.Controls.Add(lblTotalClients);
            panel5.Location = new Point(702, 71);
            panel5.Name = "panel5";
            panel5.Size = new Size(136, 76);
            panel5.TabIndex = 2;
            // 
            // lblTotalClients
            // 
            lblTotalClients.AutoSize = true;
            lblTotalClients.Location = new Point(26, 25);
            lblTotalClients.Name = "lblTotalClients";
            lblTotalClients.Size = new Size(90, 20);
            lblTotalClients.TabIndex = 3;
            lblTotalClients.Text = "Total Clients";
            lblTotalClients.Click += label6_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(0, 192, 192);
            panel4.Controls.Add(lblVoituresLouees);
            panel4.Location = new Point(466, 71);
            panel4.Name = "panel4";
            panel4.Size = new Size(136, 76);
            panel4.TabIndex = 2;
            // 
            // lblVoituresLouees
            // 
            lblVoituresLouees.AutoSize = true;
            lblVoituresLouees.Location = new Point(42, 25);
            lblVoituresLouees.Name = "lblVoituresLouees";
            lblVoituresLouees.Size = new Size(55, 20);
            lblVoituresLouees.TabIndex = 2;
            lblVoituresLouees.Text = "Louées";
            lblVoituresLouees.Click += lblVoituresLouees_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(255, 255, 128);
            panel3.Controls.Add(lblVoituresDisponibles);
            panel3.Location = new Point(255, 71);
            panel3.Name = "panel3";
            panel3.Size = new Size(136, 76);
            panel3.TabIndex = 2;
            panel3.Paint += panel3_Paint;
            // 
            // lblVoituresDisponibles
            // 
            lblVoituresDisponibles.AutoSize = true;
            lblVoituresDisponibles.Location = new Point(27, 25);
            lblVoituresDisponibles.Name = "lblVoituresDisponibles";
            lblVoituresDisponibles.Size = new Size(81, 20);
            lblVoituresDisponibles.TabIndex = 1;
            lblVoituresDisponibles.Text = "Disponible";
            lblVoituresDisponibles.Click += lblVoituresDisponibles_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 192, 0);
            panel2.Controls.Add(lblTotalVoitures);
            panel2.ForeColor = Color.Black;
            panel2.Location = new Point(52, 71);
            panel2.Name = "panel2";
            panel2.Size = new Size(136, 76);
            panel2.TabIndex = 1;
            // 
            // lblTotalVoitures
            // 
            lblTotalVoitures.AutoSize = true;
            lblTotalVoitures.Location = new Point(11, 25);
            lblTotalVoitures.Name = "lblTotalVoitures";
            lblTotalVoitures.Size = new Size(101, 20);
            lblTotalVoitures.TabIndex = 0;
            lblTotalVoitures.Text = "Totale Voiture";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(63, 17);
            label2.Name = "label2";
            label2.Size = new Size(268, 32);
            label2.TabIndex = 0;
            label2.Text = "Statistique Globales";
            // 
            // btnActualiser
            // 
            btnActualiser.Location = new Point(1283, 22);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(94, 29);
            btnActualiser.TabIndex = 2;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // dgvVoitures
            // 
            dgvVoitures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVoitures.Location = new Point(58, 318);
            dgvVoitures.Name = "dgvVoitures";
            dgvVoitures.RowHeadersWidth = 51;
            dgvVoitures.Size = new Size(620, 161);
            dgvVoitures.TabIndex = 3;
            // 
            // dgvClients
            // 
            dgvClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClients.Location = new Point(757, 318);
            dgvClients.Name = "dgvClients";
            dgvClients.RowHeadersWidth = 51;
            dgvClients.Size = new Size(620, 161);
            dgvClients.TabIndex = 4;
            // 
            // dgvLocationsEnCours
            // 
            dgvLocationsEnCours.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLocationsEnCours.Location = new Point(58, 539);
            dgvLocationsEnCours.Name = "dgvLocationsEnCours";
            dgvLocationsEnCours.RowHeadersWidth = 51;
            dgvLocationsEnCours.Size = new Size(1327, 162);
            dgvLocationsEnCours.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(125, 272);
            label3.Name = "label3";
            label3.Size = new Size(180, 24);
            label3.TabIndex = 6;
            label3.Text = "Liste des Voitures";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(109, 495);
            label4.Name = "label4";
            label4.Size = new Size(196, 24);
            label4.TabIndex = 7;
            label4.Text = "Location en  Cours ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(192, 192, 0);
            label5.Location = new Point(757, 272);
            label5.Name = "label5";
            label5.Size = new Size(167, 24);
            label5.TabIndex = 8;
            label5.Text = "Liste des Clients";
            // 
            // FormRapport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1454, 738);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dgvLocationsEnCours);
            Controls.Add(dgvClients);
            Controls.Add(dgvVoitures);
            Controls.Add(btnActualiser);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "FormRapport";
            Text = "FormRapport";
            Load += FormRapport_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVoitures).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLocationsEnCours).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Panel panel7;
        private Panel panel6;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Label label2;
        private Label lblRevenuTotal;
        private Label lblTotalLocations;
        private Label lblTotalClients;
        private Label lblVoituresLouees;
        private Label lblVoituresDisponibles;
        private Label lblTotalVoitures;
        private Button btnActualiser;
        private DataGridView dgvVoitures;
        private DataGridView dgvClients;
        private DataGridView dgvLocationsEnCours;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}