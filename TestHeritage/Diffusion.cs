using System;

namespace TestHeritage
{
    [SerializableAttribute]
    public abstract class Diffusion : IComparable
    {
        protected String titre;
        protected int annee;

        public Diffusion(String titre, int annee)
        {
            this.titre = titre;
            this.annee = annee;
        }

        public String getTitre()
        {
            return this.titre;
        }
        public int getAnnee()
        {
            return this.annee;
        }

        public int CompareTo(object obj)
        {
            return titre.CompareTo(((Diffusion)obj).titre);
        }
    }

    [SerializableAttribute]
    public class Film : Diffusion
    {
        private int recette;

        public Film(String titre, int annee, int recette) : base(titre, annee)
        {
            this.recette = recette;
        }

        public override string ToString()
        {
            return base.annee + " " + base.titre + " (recette = " + this.recette + ")";
        }

        public int getRecette()
        {
            return this.recette;
        }
    }

    [SerializableAttribute]
    public class Serie : Diffusion
    {
        private int nbEpisodes;
        public Serie(String titre, int annee,
       int nbEpisodes) : base(titre, annee)
        {
            this.nbEpisodes = nbEpisodes;
        }

        public override string ToString()
        {
            return base.annee + " " + base.titre + " (nb épisodes = " + this.nbEpisodes + ")";
        }

        public int getNbEpisodes()
        {
            return this.nbEpisodes;
        }
    }

}
