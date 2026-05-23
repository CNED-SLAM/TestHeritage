namespace TestHeritage
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.rdbFilm = new System.Windows.Forms.RadioButton();
            this.rdbSerie = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblRecette = new System.Windows.Forms.Label();
            this.lblNbEpisodes = new System.Windows.Forms.Label();
            this.txtAnnee = new System.Windows.Forms.TextBox();
            this.txtTitre = new System.Windows.Forms.TextBox();
            this.txtRecette = new System.Windows.Forms.TextBox();
            this.txtNbEpisodes = new System.Windows.Forms.TextBox();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.lstDiffusion = new System.Windows.Forms.ListBox();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // rdbFilm
            // 
            this.rdbFilm.AutoSize = true;
            this.rdbFilm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.rdbFilm.Location = new System.Drawing.Point(13, 13);
            this.rdbFilm.Name = "rdbFilm";
            this.rdbFilm.Size = new System.Drawing.Size(40, 17);
            this.rdbFilm.TabIndex = 0;
            this.rdbFilm.TabStop = true;
            this.rdbFilm.Text = "film";
            this.rdbFilm.UseVisualStyleBackColor = true;
            this.rdbFilm.CheckedChanged += new System.EventHandler(this.rdbFilm_CheckedChanged);
            // 
            // rdbSerie
            // 
            this.rdbSerie.AutoSize = true;
            this.rdbSerie.ForeColor = System.Drawing.Color.Blue;
            this.rdbSerie.Location = new System.Drawing.Point(60, 13);
            this.rdbSerie.Name = "rdbSerie";
            this.rdbSerie.Size = new System.Drawing.Size(47, 17);
            this.rdbSerie.TabIndex = 1;
            this.rdbSerie.TabStop = true;
            this.rdbSerie.Text = "série";
            this.rdbSerie.UseVisualStyleBackColor = true;
            this.rdbSerie.CheckedChanged += new System.EventHandler(this.rdbSerie_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "titre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 69);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "année";
            // 
            // lblRecette
            // 
            this.lblRecette.AutoSize = true;
            this.lblRecette.Location = new System.Drawing.Point(10, 95);
            this.lblRecette.Name = "lblRecette";
            this.lblRecette.Size = new System.Drawing.Size(40, 13);
            this.lblRecette.TabIndex = 4;
            this.lblRecette.Text = "recette";
            // 
            // lblNbEpisodes
            // 
            this.lblNbEpisodes.AutoSize = true;
            this.lblNbEpisodes.Location = new System.Drawing.Point(10, 121);
            this.lblNbEpisodes.Name = "lblNbEpisodes";
            this.lblNbEpisodes.Size = new System.Drawing.Size(64, 13);
            this.lblNbEpisodes.TabIndex = 5;
            this.lblNbEpisodes.Text = "nb épisodes";
            // 
            // txtAnnee
            // 
            this.txtAnnee.Location = new System.Drawing.Point(84, 66);
            this.txtAnnee.Name = "txtAnnee";
            this.txtAnnee.Size = new System.Drawing.Size(151, 20);
            this.txtAnnee.TabIndex = 6;
            // 
            // txtTitre
            // 
            this.txtTitre.Location = new System.Drawing.Point(84, 40);
            this.txtTitre.Name = "txtTitre";
            this.txtTitre.Size = new System.Drawing.Size(151, 20);
            this.txtTitre.TabIndex = 7;
            // 
            // txtRecette
            // 
            this.txtRecette.Location = new System.Drawing.Point(84, 92);
            this.txtRecette.Name = "txtRecette";
            this.txtRecette.Size = new System.Drawing.Size(151, 20);
            this.txtRecette.TabIndex = 8;
            // 
            // txtNbEpisodes
            // 
            this.txtNbEpisodes.Location = new System.Drawing.Point(84, 118);
            this.txtNbEpisodes.Name = "txtNbEpisodes";
            this.txtNbEpisodes.Size = new System.Drawing.Size(151, 20);
            this.txtNbEpisodes.TabIndex = 9;
            // 
            // btnAjouter
            // 
            this.btnAjouter.Location = new System.Drawing.Point(15, 144);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(220, 23);
            this.btnAjouter.TabIndex = 10;
            this.btnAjouter.Text = "ajouter";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // lstDiffusion
            // 
            this.lstDiffusion.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstDiffusion.FormattingEnabled = true;
            this.lstDiffusion.Location = new System.Drawing.Point(15, 173);
            this.lstDiffusion.Name = "lstDiffusion";
            this.lstDiffusion.Size = new System.Drawing.Size(220, 212);
            this.lstDiffusion.TabIndex = 11;
            this.lstDiffusion.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstDiffusion_DrawItem);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Location = new System.Drawing.Point(15, 391);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(220, 23);
            this.btnSupprimer.TabIndex = 12;
            this.btnSupprimer.Text = "supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(245, 422);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.lstDiffusion);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.txtNbEpisodes);
            this.Controls.Add(this.txtRecette);
            this.Controls.Add(this.txtTitre);
            this.Controls.Add(this.txtAnnee);
            this.Controls.Add(this.lblNbEpisodes);
            this.Controls.Add(this.lblRecette);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rdbSerie);
            this.Controls.Add(this.rdbFilm);
            this.Name = "Form1";
            this.Text = "Diffusion";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rdbFilm;
        private System.Windows.Forms.RadioButton rdbSerie;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblRecette;
        private System.Windows.Forms.Label lblNbEpisodes;
        private System.Windows.Forms.TextBox txtAnnee;
        private System.Windows.Forms.TextBox txtTitre;
        private System.Windows.Forms.TextBox txtRecette;
        private System.Windows.Forms.TextBox txtNbEpisodes;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.ListBox lstDiffusion;
        private System.Windows.Forms.Button btnSupprimer;
    }
}

