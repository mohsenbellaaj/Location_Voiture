namespace locationvoituree.Forms
{
    partial class FormVoitures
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
            dgvVoitures = new DataGridView();
            btnNouveau = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnAjouter = new Button();
            label9 = new Label();
            txtKilometrage = new TextBox();
            txtCouleur = new TextBox();
            txtPrix = new TextBox();
            txtAnnee = new TextBox();
            txtModele = new TextBox();
            txtMarque = new TextBox();
            txtMatricule = new TextBox();
            label8 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panelForm = new Panel();
            chkDisponible = new CheckBox();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVoitures).BeginInit();
            panelForm.SuspendLayout();
            SuspendLayout();
            // 
            // dgvVoitures
            // 
            dgvVoitures.AllowUserToAddRows = false;
            dgvVoitures.AllowUserToDeleteRows = false;
            dgvVoitures.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVoitures.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVoitures.Location = new Point(574, 12);
            dgvVoitures.MultiSelect = false;
            dgvVoitures.Name = "dgvVoitures";
            dgvVoitures.ReadOnly = true;
            dgvVoitures.RowHeadersWidth = 51;
            dgvVoitures.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVoitures.Size = new Size(704, 671);
            dgvVoitures.TabIndex = 3;
            dgvVoitures.SelectionChanged += dgvVoitures_SelectionChanged;
            // 
            // btnNouveau
            // 
            btnNouveau.BackColor = Color.FromArgb(0, 192, 192);
            btnNouveau.ForeColor = Color.White;
            btnNouveau.Location = new Point(293, 577);
            btnNouveau.Name = "btnNouveau";
            btnNouveau.Size = new Size(111, 42);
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
            btnSupprimer.Location = new Point(83, 577);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(112, 42);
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
            btnModifier.Location = new Point(293, 471);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(111, 41);
            btnModifier.TabIndex = 18;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = false;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.BackColor = Color.FromArgb(152, 200, 50);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.Location = new Point(83, 471);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(112, 41);
            btnAjouter.TabIndex = 17;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = false;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(262, 232);
            label9.Name = "label9";
            label9.Size = new Size(66, 20);
            label9.TabIndex = 16;
            label9.Text = "Prix/Jour";
            label9.Click += label9_Click;
            // 
            // txtKilometrage
            // 
            txtKilometrage.Location = new Point(322, 293);
            txtKilometrage.Name = "txtKilometrage";
            txtKilometrage.Size = new Size(168, 27);
            txtKilometrage.TabIndex = 14;
            // 
            // txtCouleur
            // 
            txtCouleur.Location = new Point(95, 293);
            txtCouleur.Name = "txtCouleur";
            txtCouleur.Size = new Size(112, 27);
            txtCouleur.TabIndex = 13;
            // 
            // txtPrix
            // 
            txtPrix.Location = new Point(344, 232);
            txtPrix.Name = "txtPrix";
            txtPrix.Size = new Size(146, 27);
            txtPrix.TabIndex = 12;
            // 
            // txtAnnee
            // 
            txtAnnee.Location = new Point(83, 232);
            txtAnnee.Name = "txtAnnee";
            txtAnnee.Size = new Size(146, 27);
            txtAnnee.TabIndex = 11;
            // 
            // txtModele
            // 
            txtModele.Location = new Point(107, 183);
            txtModele.Name = "txtModele";
            txtModele.Size = new Size(146, 27);
            txtModele.TabIndex = 10;
            // 
            // txtMarque
            // 
            txtMarque.Location = new Point(95, 123);
            txtMarque.Name = "txtMarque";
            txtMarque.Size = new Size(144, 27);
            txtMarque.TabIndex = 9;
            // 
            // txtMatricule
            // 
            txtMatricule.Location = new Point(95, 52);
            txtMatricule.Name = "txtMatricule";
            txtMatricule.Size = new Size(152, 27);
            txtMatricule.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(225, 296);
            label8.Name = "label8";
            label8.Size = new Size(91, 20);
            label8.TabIndex = 7;
            label8.Text = "Kilometrage";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 300);
            label6.Name = "label6";
            label6.Size = new Size(60, 20);
            label6.TabIndex = 5;
            label6.Text = "Couleur";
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
            label4.Location = new Point(16, 239);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 3;
            label4.Text = "Annee";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 190);
            label3.Name = "label3";
            label3.Size = new Size(60, 20);
            label3.TabIndex = 2;
            label3.Text = "Modele";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 126);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Marque";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 52);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 0;
            label1.Text = "Matricule";
            // 
            // panelForm
            // 
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            panelForm.Controls.Add(chkDisponible);
            panelForm.Controls.Add(label10);
            panelForm.Controls.Add(btnNouveau);
            panelForm.Controls.Add(btnSupprimer);
            panelForm.Controls.Add(btnModifier);
            panelForm.Controls.Add(btnAjouter);
            panelForm.Controls.Add(label9);
            panelForm.Controls.Add(txtKilometrage);
            panelForm.Controls.Add(txtCouleur);
            panelForm.Controls.Add(txtPrix);
            panelForm.Controls.Add(txtAnnee);
            panelForm.Controls.Add(txtModele);
            panelForm.Controls.Add(txtMarque);
            panelForm.Controls.Add(txtMatricule);
            panelForm.Controls.Add(label8);
            panelForm.Controls.Add(label6);
            panelForm.Controls.Add(label5);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(label1);
            panelForm.Location = new Point(24, 12);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(533, 700);
            panelForm.TabIndex = 2;
            // 
            // chkDisponible
            // 
            chkDisponible.AutoSize = true;
            chkDisponible.Checked = true;
            chkDisponible.CheckState = CheckState.Checked;
            chkDisponible.Location = new Point(38, 378);
            chkDisponible.Name = "chkDisponible";
            chkDisponible.Size = new Size(103, 24);
            chkDisponible.TabIndex = 22;
            chkDisponible.Text = "Disponible";
            chkDisponible.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(168, 9);
            label10.Name = "label10";
            label10.Size = new Size(175, 24);
            label10.TabIndex = 21;
            label10.Text = "Informations Voitures";
            // 
            // FormVoitures
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1499, 746);
            Controls.Add(dgvVoitures);
            Controls.Add(panelForm);
            Name = "FormVoitures";
            Text = "FormVoitures";
            Load += FormVoitures_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVoitures).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvVoitures;
        private Button btnNouveau;
        private Button btnSupprimer;
        private Button btnModifier;
        private Button btnAjouter;
        private Label label9;
        private TextBox txtKilometrage;
        private TextBox txtCouleur;
        private TextBox txtPrix;
        private TextBox txtAnnee;
        private TextBox txtModele;
        private TextBox txtMarque;
        private TextBox txtMatricule;
        private Label label8;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panelForm;
        private Label label10;
        private CheckBox chkDisponible;
    }
}