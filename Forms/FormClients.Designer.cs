namespace locationvoituree.Forms
{
    partial class FormClients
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
            btnNouveau = new Button();
            btnSupprimer = new Button();
            btnModifier = new Button();
            btnAjouter = new Button();
            label9 = new Label();
            dtpDateNaissance = new DateTimePicker();
            txtNumeroPermis = new TextBox();
            txtAdresse = new TextBox();
            txtEmail = new TextBox();
            txtTelephone = new TextBox();
            txtCIN = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvClients = new DataGridView();
            panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            SuspendLayout();
            // 
            // panelForm
            // 
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            panelForm.Controls.Add(btnNouveau);
            panelForm.Controls.Add(btnSupprimer);
            panelForm.Controls.Add(btnModifier);
            panelForm.Controls.Add(btnAjouter);
            panelForm.Controls.Add(label9);
            panelForm.Controls.Add(dtpDateNaissance);
            panelForm.Controls.Add(txtNumeroPermis);
            panelForm.Controls.Add(txtAdresse);
            panelForm.Controls.Add(txtEmail);
            panelForm.Controls.Add(txtTelephone);
            panelForm.Controls.Add(txtCIN);
            panelForm.Controls.Add(txtPrenom);
            panelForm.Controls.Add(txtNom);
            panelForm.Controls.Add(label8);
            panelForm.Controls.Add(label7);
            panelForm.Controls.Add(label6);
            panelForm.Controls.Add(label5);
            panelForm.Controls.Add(label4);
            panelForm.Controls.Add(label3);
            panelForm.Controls.Add(label2);
            panelForm.Controls.Add(label1);
            panelForm.Location = new Point(20, 20);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(533, 700);
            panelForm.TabIndex = 0;
            // 
            // btnNouveau
            // 
            btnNouveau.BackColor = Color.FromArgb(0, 192, 192);
            btnNouveau.ForeColor = Color.White;
            btnNouveau.Location = new Point(305, 606);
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
            btnSupprimer.Location = new Point(107, 606);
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
            btnModifier.Location = new Point(305, 536);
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
            btnAjouter.Location = new Point(107, 536);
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
            label9.Location = new Point(16, 243);
            label9.Name = "label9";
            label9.Size = new Size(46, 20);
            label9.TabIndex = 16;
            label9.Text = "Email";
            // 
            // dtpDateNaissance
            // 
            dtpDateNaissance.Format = DateTimePickerFormat.Short;
            dtpDateNaissance.Location = new Point(122, 374);
            dtpDateNaissance.Name = "dtpDateNaissance";
            dtpDateNaissance.Size = new Size(250, 27);
            dtpDateNaissance.TabIndex = 15;
            // 
            // txtNumeroPermis
            // 
            txtNumeroPermis.Location = new Point(167, 433);
            txtNumeroPermis.Name = "txtNumeroPermis";
            txtNumeroPermis.Size = new Size(217, 27);
            txtNumeroPermis.TabIndex = 14;
            // 
            // txtAdresse
            // 
            txtAdresse.Location = new Point(95, 293);
            txtAdresse.Name = "txtAdresse";
            txtAdresse.Size = new Size(277, 27);
            txtAdresse.TabIndex = 13;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(107, 236);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(146, 27);
            txtEmail.TabIndex = 12;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(107, 180);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(146, 27);
            txtTelephone.TabIndex = 11;
            // 
            // txtCIN
            // 
            txtCIN.Location = new Point(67, 127);
            txtCIN.Name = "txtCIN";
            txtCIN.Size = new Size(146, 27);
            txtCIN.TabIndex = 10;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(75, 76);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(144, 27);
            txtPrenom.TabIndex = 9;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(67, 13);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(152, 27);
            txtNom.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(8, 436);
            label8.Name = "label8";
            label8.Size = new Size(133, 20);
            label8.TabIndex = 7;
            label8.Text = "Numero de permis";
            label8.Click += label8_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(8, 374);
            label7.Name = "label7";
            label7.Size = new Size(108, 20);
            label7.TabIndex = 6;
            label7.Text = "Date naissance";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(16, 300);
            label6.Name = "label6";
            label6.Size = new Size(61, 20);
            label6.TabIndex = 5;
            label6.Text = "Adresse";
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
            label4.Location = new Point(16, 187);
            label4.Name = "label4";
            label4.Size = new Size(85, 20);
            label4.TabIndex = 3;
            label4.Text = "Téléphone :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 134);
            label3.Name = "label3";
            label3.Size = new Size(30, 20);
            label3.TabIndex = 2;
            label3.Text = "Cin";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 83);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Prénom";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 16);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Nom:";
            // 
            // dgvClients
            // 
            dgvClients.AllowUserToAddRows = false;
            dgvClients.AllowUserToDeleteRows = false;
            dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClients.Location = new Point(570, 20);
            dgvClients.MultiSelect = false;
            dgvClients.Name = "dgvClients";
            dgvClients.ReadOnly = true;
            dgvClients.RowHeadersWidth = 51;
            dgvClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClients.Size = new Size(704, 671);
            dgvClients.TabIndex = 1;
            dgvClients.SelectionChanged += dgvClients_SelectionChanged;
            // 
            // FormClients
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1362, 748);
            Controls.Add(dgvClients);
            Controls.Add(panelForm);
            Name = "FormClients";
            Text = "FormClients";
            Load += FormClients_Load;
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelForm;
        private DateTimePicker dtpDateNaissance;
        private TextBox txtNumeroPermis;
        private TextBox txtAdresse;
        private TextBox txtEmail;
        private TextBox txtTelephone;
        private TextBox txtCIN;
        private TextBox txtPrenom;
        private TextBox txtNom;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label9;
        private Button btnNouveau;
        private Button btnSupprimer;
        private Button btnModifier;
        private Button btnAjouter;
        private DataGridView dgvClients;
    }
}