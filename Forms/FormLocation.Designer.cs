namespace locationvoituree.Forms
{
    partial class FormLocation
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
            panelForm = new Panel();
            lblNombreJours = new Label();
            lblPrixJour = new Label();
            label7 = new Label();
            cmbVoiture = new ComboBox();
            cmbClient = new ComboBox();
            btnTerminer = new Button();
            label3 = new Label();
            txtRemarques = new TextBox();
            cmbStatut = new ComboBox();
            dtpDateDebut = new DateTimePicker();
            dtpDateFin = new DateTimePicker();
            label10 = new Label();
            btnNouveau = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnAjouter = new Button();
            label9 = new Label();
            txtPrixTotal = new TextBox();
            label8 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvLocations = new DataGridView();
            panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocations).BeginInit();
            SuspendLayout();
            // 
            // panelForm
            // 
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            panelForm.Controls.Add(lblNombreJours);
            panelForm.Controls.Add(lblPrixJour);
            panelForm.Controls.Add(label7);
            panelForm.Controls.Add(cmbVoiture);
            panelForm.Controls.Add(cmbClient);
            panelForm.Controls.Add(btnTerminer);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(txtRemarques);
            panelForm.Controls.Add(cmbStatut);
            panelForm.Controls.Add(dtpDateDebut);
            panelForm.Controls.Add(dtpDateFin);
            panelForm.Controls.Add(label10);
            panelForm.Controls.Add(btnNouveau);
            panelForm.Controls.Add(btnSupprimer);
            panelForm.Controls.Add(btnModifier);
            panelForm.Controls.Add(btnAjouter);
            panelForm.Controls.Add(label9);
            panelForm.Controls.Add(txtPrixTotal);
            panelForm.Controls.Add(label8);
            panelForm.Controls.Add(label6);
            panelForm.Controls.Add(label5);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(label1);
            panelForm.Location = new Point(64, 23);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(533, 700);
            panelForm.TabIndex = 4;
            // 
            // lblNombreJours
            // 
            lblNombreJours.AutoSize = true;
            lblNombreJours.Location = new Point(16, 370);
            lblNombreJours.Name = "lblNombreJours";
            lblNombreJours.Size = new Size(0, 20);
            lblNombreJours.TabIndex = 33;
            // 
            // lblPrixJour
            // 
            lblPrixJour.AutoSize = true;
            lblPrixJour.Location = new Point(38, 171);
            lblPrixJour.Name = "lblPrixJour";
            lblPrixJour.Size = new Size(0, 20);
            lblPrixJour.TabIndex = 32;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(38, 171);
            label7.Name = "label7";
            label7.Size = new Size(0, 20);
            label7.TabIndex = 31;
            // 
            // cmbVoiture
            // 
            cmbVoiture.FormattingEnabled = true;
            cmbVoiture.Location = new Point(104, 118);
            cmbVoiture.Name = "cmbVoiture";
            cmbVoiture.Size = new Size(346, 28);
            cmbVoiture.TabIndex = 30;
            cmbVoiture.SelectedIndexChanged += cmbVoiture_SelectedIndexChanged;
            // 
            // cmbClient
            // 
            cmbClient.FormattingEnabled = true;
            cmbClient.Location = new Point(104, 44);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(346, 28);
            cmbClient.TabIndex = 29;
            // 
            // btnTerminer
            // 
            btnTerminer.BackColor = Color.FromArgb(192, 0, 192);
            btnTerminer.Enabled = false;
            btnTerminer.ForeColor = Color.White;
            btnTerminer.Location = new Point(206, 583);
            btnTerminer.Name = "btnTerminer";
            btnTerminer.Size = new Size(111, 41);
            btnTerminer.TabIndex = 28;
            btnTerminer.Text = "Terminer";
            btnTerminer.UseVisualStyleBackColor = false;
            btnTerminer.Click += btnTerminer_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 416);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 27;
            label3.Text = "Remarque";
            // 
            // txtRemarques
            // 
            txtRemarques.Location = new Point(139, 409);
            txtRemarques.Multiline = true;
            txtRemarques.Name = "txtRemarques";
            txtRemarques.Size = new Size(281, 91);
            txtRemarques.TabIndex = 26;
            // 
            // cmbStatut
            // 
            cmbStatut.FormattingEnabled = true;
            cmbStatut.Items.AddRange(new object[] { "En cours ", "Terminer", "Annuler" });
            cmbStatut.Location = new Point(330, 331);
            cmbStatut.Name = "cmbStatut";
            cmbStatut.Size = new Size(151, 28);
            cmbStatut.TabIndex = 25;
            // 
            // dtpDateDebut
            // 
            dtpDateDebut.Format = DateTimePickerFormat.Short;
            dtpDateDebut.Location = new Point(95, 227);
            dtpDateDebut.Name = "dtpDateDebut";
            dtpDateDebut.Size = new Size(169, 27);
            dtpDateDebut.TabIndex = 24;
            // 
            // dtpDateFin
            // 
            dtpDateFin.Format = DateTimePickerFormat.Short;
            dtpDateFin.Location = new Point(330, 230);
            dtpDateFin.Name = "dtpDateFin";
            dtpDateFin.Size = new Size(169, 27);
            dtpDateFin.TabIndex = 23;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(168, 9);
            label10.Name = "label10";
            label10.Size = new Size(149, 24);
            label10.TabIndex = 21;
            label10.Text = "Nouvelle Location";
            // 
            // btnNouveau
            // 
            btnNouveau.BackColor = Color.FromArgb(0, 192, 192);
            btnNouveau.ForeColor = Color.White;
            btnNouveau.Location = new Point(330, 623);
            btnNouveau.Name = "btnNouveau";
            btnNouveau.Size = new Size(151, 47);
            btnNouveau.TabIndex = 20;
            btnNouveau.Text = "Nouveau";
            btnNouveau.UseVisualStyleBackColor = false;
            btnNouveau.Click += btnNouveau_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.BackColor = Color.FromArgb(255, 128, 128);
            btnSupprimer.Enabled = false;
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.Location = new Point(52, 628);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(155, 42);
            btnSupprimer.TabIndex = 19;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = false;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnModifier
            // 
            btnModifier.BackColor = Color.FromArgb(200, 128, 0);
            btnModifier.Enabled = false;
            btnModifier.ForeColor = Color.White;
            btnModifier.Location = new Point(330, 531);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(151, 46);
            btnModifier.TabIndex = 18;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(152, 200, 50);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(52, 536);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(156, 41);
            btnAjouter.TabIndex = 17;
            btnAjouter.Text = "Créer Location";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(262, 232);
            label9.Name = "label9";
            label9.Size = new Size(62, 20);
            label9.TabIndex = 16;
            label9.Text = "Date fin";
            // 
            // txtPrixTotal
            // 
            txtPrixTotal.Location = new Point(95, 328);
            txtPrixTotal.Name = "txtPrixTotal";
            txtPrixTotal.ReadOnly = true;
            txtPrixTotal.Size = new Size(112, 27);
            txtPrixTotal.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(242, 338);
            label8.Name = "label8";
            label8.Size = new Size(48, 20);
            label8.TabIndex = 7;
            label8.Text = "Statut";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 331);
            label6.Name = "label6";
            label6.Size = new Size(68, 20);
            label6.TabIndex = 5;
            label6.Text = "Prix total";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(38, 331);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 230);
            label4.Name = "label4";
            label4.Size = new Size(84, 20);
            label4.TabIndex = 3;
            label4.Text = "Date début";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 126);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 1;
            label2.Text = "Voiture";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 52);
            label1.Name = "label1";
            label1.Size = new Size(47, 20);
            label1.TabIndex = 0;
            label1.Text = "Client";
            // 
            // dgvLocations
            // 
            dgvLocations.AllowUserToAddRows = false;
            dgvLocations.AllowUserToDeleteRows = false;
            dgvLocations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLocations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLocations.Location = new Point(614, 23);
            dgvLocations.MultiSelect = false;
            dgvLocations.Name = "dgvLocations";
            dgvLocations.ReadOnly = true;
            dgvLocations.RowHeadersWidth = 51;
            dgvLocations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLocations.Size = new Size(704, 671);
            dgvLocations.TabIndex = 5;
            // 
            // FormLocation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1382, 746);
            Controls.Add(panelForm);
            Controls.Add(dgvLocations);
            Name = "FormLocation";
            Text = "FormLocation";
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocations).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelForm;
        private Label label10;
        private Button btnNouveau;
        private Button btnSupprimer;
        private Button btnModifier;
        private Button btnAjouter;
        private Label label9;
        private TextBox txtPrixTotal;
        private TextBox txtMarque;
        private TextBox txtMatricule;
        private Label label8;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label1;
        private DataGridView dgvLocations;
        private Button btnTerminer;
        private Label label3;
        private TextBox txtRemarques;
        private ComboBox comboBox1;
        private DateTimePicker dtpDateDebut;
        private ComboBox cmbStatut;
        private DateTimePicker dtpDateFin;
        private ComboBox cmbVoiture;
        private ComboBox cmbClient;
        private Label label7;
        private Label lblNombreJours;
        private Label lblPrixJour;
    }
}