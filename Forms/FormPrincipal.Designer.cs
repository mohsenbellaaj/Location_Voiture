namespace locationvoituree
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            ajouteClientsToolStripMenuItem = new ToolStripMenuItem();
            ajouteClientsToolStripMenuItem1 = new ToolStripMenuItem();
            locationsToolStripMenuItem = new ToolStripMenuItem();
            rapportToolStripMenuItem = new ToolStripMenuItem();
            panel1 = new Panel();
            btnRapport = new Button();
            btnLocations = new Button();
            btnClients = new Button();
            btnVoitures = new Button();
            label2 = new Label();
            label1 = new Label();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { ajouteClientsToolStripMenuItem, ajouteClientsToolStripMenuItem1, locationsToolStripMenuItem, rapportToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // ajouteClientsToolStripMenuItem
            // 
            ajouteClientsToolStripMenuItem.Name = "ajouteClientsToolStripMenuItem";
            ajouteClientsToolStripMenuItem.Size = new Size(76, 24);
            ajouteClientsToolStripMenuItem.Text = "Voitures";
            ajouteClientsToolStripMenuItem.Click += ajouteClientsToolStripMenuItem_Click;
            // 
            // ajouteClientsToolStripMenuItem1
            // 
            ajouteClientsToolStripMenuItem1.Name = "ajouteClientsToolStripMenuItem1";
            ajouteClientsToolStripMenuItem1.Size = new Size(67, 24);
            ajouteClientsToolStripMenuItem1.Text = "Clients";
            ajouteClientsToolStripMenuItem1.Click += ajouteClientsToolStripMenuItem1_Click;
            // 
            // locationsToolStripMenuItem
            // 
            locationsToolStripMenuItem.Name = "locationsToolStripMenuItem";
            locationsToolStripMenuItem.Size = new Size(86, 24);
            locationsToolStripMenuItem.Text = "Locations";
            locationsToolStripMenuItem.Click += locationsToolStripMenuItem_Click;
            // 
            // rapportToolStripMenuItem
            // 
            rapportToolStripMenuItem.Name = "rapportToolStripMenuItem";
            rapportToolStripMenuItem.Size = new Size(77, 24);
            rapportToolStripMenuItem.Text = "Rapport";
            rapportToolStripMenuItem.Click += rapportToolStripMenuItem_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(btnRapport);
            panel1.Controls.Add(btnLocations);
            panel1.Controls.Add(btnClients);
            panel1.Controls.Add(btnVoitures);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 28);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(50);
            panel1.Size = new Size(800, 504);
            panel1.TabIndex = 1;
            // 
            // btnRapport
            // 
            btnRapport.BackColor = Color.FromArgb(155, 89, 182);
            btnRapport.FlatStyle = FlatStyle.Flat;
            btnRapport.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRapport.ForeColor = Color.White;
            btnRapport.Location = new Point(213, 372);
            btnRapport.Name = "btnRapport";
            btnRapport.Size = new Size(300, 50);
            btnRapport.TabIndex = 5;
            btnRapport.Text = "📊 Voir le Rapport";
            btnRapport.UseVisualStyleBackColor = false;
            btnRapport.Click += btnRapport_Click;
            // 
            // btnLocations
            // 
            btnLocations.BackColor = Color.FromArgb(230, 126, 34);
            btnLocations.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLocations.ForeColor = Color.White;
            btnLocations.Location = new Point(213, 316);
            btnLocations.Name = "btnLocations";
            btnLocations.Size = new Size(300, 50);
            btnLocations.TabIndex = 4;
            btnLocations.Text = "📋 Gérer les Locations";
            btnLocations.UseVisualStyleBackColor = false;
            btnLocations.Click += btnLocations_Click;
            // 
            // btnClients
            // 
            btnClients.BackColor = Color.FromArgb(46, 204, 113);
            btnClients.FlatStyle = FlatStyle.Flat;
            btnClients.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClients.ForeColor = Color.White;
            btnClients.Location = new Point(213, 260);
            btnClients.Name = "btnClients";
            btnClients.Size = new Size(300, 50);
            btnClients.TabIndex = 3;
            btnClients.Text = "👥 Gérer les Clients";
            btnClients.UseVisualStyleBackColor = false;
            btnClients.Click += btnClients_Click;
            // 
            // btnVoitures
            // 
            btnVoitures.BackColor = Color.FromArgb(52, 152, 219);
            btnVoitures.FlatStyle = FlatStyle.Flat;
            btnVoitures.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVoitures.ForeColor = Color.White;
            btnVoitures.Location = new Point(213, 204);
            btnVoitures.Name = "btnVoitures";
            btnVoitures.Size = new Size(300, 50);
            btnVoitures.TabIndex = 2;
            btnVoitures.Text = "🚗 Gérer les Voitures";
            btnVoitures.UseVisualStyleBackColor = false;
            btnVoitures.Click += btnVoitures_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Narrow", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(231, 76, 60);
            label2.Location = new Point(213, 135);
            label2.Name = "label2";
            label2.Size = new Size(288, 55);
            label2.TabIndex = 1;
            label2.Text = "DE VOITURES";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Narrow", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(41, 128, 185);
            label1.Location = new Point(150, 80);
            label1.Name = "label1";
            label1.Size = new Size(473, 55);
            label1.TabIndex = 0;
            label1.Text = "GESTION DE LOCATION";
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 532);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "Gestion Location de Voitures";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem ajouteClientsToolStripMenuItem;
        private ToolStripMenuItem ajouteClientsToolStripMenuItem1;
        private ToolStripMenuItem locationsToolStripMenuItem;
        private ToolStripMenuItem rapportToolStripMenuItem;
        private Panel panel1;
        private Label label1;
        private Button btnRapport;
        private Button btnLocations;
        private Button btnClients;
        private Button btnVoitures;
        private Label label2;
    }
}
