using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace TestHeritage
{
    public partial class Form1 : Form
    {
        private List<Diffusion> lesDiffusions = new List<Diffusion>();
        private String nomFic = "sauvdiffusions";

        public Form1()
        {
            InitializeComponent();
        }

        private void RestrictionAjout()
        {
            lblRecette.Visible = rdbFilm.Checked;
            txtRecette.Visible = rdbFilm.Checked;
            lblNbEpisodes.Visible = !rdbFilm.Checked;
            txtNbEpisodes.Visible = !rdbFilm.Checked;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RestrictionAjout();
            Object obj = Serialise.Recup(nomFic);
            if (obj != null)
            {
                lesDiffusions = (List<Diffusion>)obj;
                MajLstDiffusion();
            }
        }

        private void rdbFilm_CheckedChanged(object sender, EventArgs e)
        {
            RestrictionAjout();
        }

        private void rdbSerie_CheckedChanged(object sender, EventArgs e)
        {
            RestrictionAjout();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Diffusion uneDiffusion;
            if (rdbFilm.Checked)
            {
                uneDiffusion = new Film(txtTitre.Text, int.Parse(txtAnnee.Text), int.Parse(txtRecette.Text));
            }
            else
            {
                uneDiffusion = new Serie(txtTitre.Text, int.Parse(txtAnnee.Text), int.Parse(txtNbEpisodes.Text));
            }
            lesDiffusions.Add(uneDiffusion);
            MajLstDiffusion();
        }

        private void MajLstDiffusion()
        {
            lesDiffusions.Sort();
            BindingList<Diffusion> bdlDiffusion = new BindingList<Diffusion>(lesDiffusions);
            lstDiffusion.DataSource = bdlDiffusion;
            Serialise.Sauve(nomFic, lesDiffusions);
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (lstDiffusion.SelectedIndex != -1)
            {
                if (MessageBox.Show("Voulez-vous vraiment supprimer cette diffusion ?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    lesDiffusions.RemoveAt(lstDiffusion.SelectedIndex);
                    MajLstDiffusion();
                }
            }
        }

        private void lstDiffusion_DrawItem(object sender, DrawItemEventArgs e)
        {
            // Draw the background of the ListBox control for each item.
            e.DrawBackground();
            // récupérer la diffusion correspondante
            Diffusion laDiffusion = lesDiffusions[e.Index];
            // récupérer la couleur du bouton radio correspond
            Color couleur;
            if (laDiffusion is Film)
            {
                couleur = rdbFilm.ForeColor;
            }
            else
            {
                couleur = rdbSerie.ForeColor;
            }
            // définir la couleur du pinceau
            Brush myBrush = new SolidBrush(couleur);
            // Draw the current item text based on the current Font 
            // and the custom brush settings.
            e.Graphics.DrawString(lstDiffusion.Items[e.Index].ToString(),
                e.Font, myBrush, e.Bounds, StringFormat.GenericDefault);
            // If the ListBox has focus, draw a focus rectangle around the selected item.
            e.DrawFocusRectangle();
        }
    }
}
