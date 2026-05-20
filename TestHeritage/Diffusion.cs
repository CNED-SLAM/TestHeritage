using System;

namespace TestHeritage
{
    [SerializableAttribute]
    public abstract class Diffusion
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

        public abstract String getInfos();
    }

    [SerializableAttribute]
    public class Film : Diffusion
    {
        private int recette;

        public Film(String titre, int annee, int recette) : base(titre, annee)
        {
            this.recette = recette;
        }

        public override string getInfos()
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

        public override string getInfos()
        {
            return base.annee + " " + base.titre + " (nb épisodes = " + this.nbEpisodes + ")";
        }

        public int getNbEpisodes()
        {
            return this.nbEpisodes;
        }
    }

}
