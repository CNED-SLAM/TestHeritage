using System;

namespace TestHeritage
{
    /// <summary>
    /// Mémorise les informations d'une diffusion (film ou série) : titre et année de diffusion
    /// </summary>
    /// <seealso cref="System.IComparable" />
    [SerializableAttribute]
    public abstract class Diffusion : IComparable
    {
        /// <summary>
        /// titre du film ou de la série
        /// </summary>
        protected String titre;
        /// <summary>
        /// année de sortie
        /// </summary>
        protected int annee;

        /// <summary>
        /// Initialisation d'une nouvelle diffusion avec son titre et son année de sortie
        /// </summary>
        /// <param name="titre">titre du film ou de la série</param>
        /// <param name="annee">année de sortie du film ou de la série</param>
        public Diffusion(String titre, int annee)
        {
            this.titre = titre;
            this.annee = annee;
        }

        /// <summary>
        /// Getter suur le titre
        /// </summary>
        /// <returns></returns>
        public String getTitre()
        {
            return this.titre;
        }

        /// <summary>
        /// Getter sur l'année de sortie
        /// </summary>
        /// <returns></returns>
        public int getAnnee()
        {
            return this.annee;
        }

        /// <summary>
        /// Comparaison sur le titre
        /// </summary>
        /// <param name="obj">Objet à comparer à cette instance.</param>
        /// <returns>
        /// Valeur qui indique l'ordre relatif des objets comparés. La valeur de retour a les significations suivantes :
        /// Inférieure à zéro : cette instance précède <paramref name="obj" /> dans l'ordre de tri.
        /// Zéro : cette instance se produit à la même position dans l'ordre de tri que <paramref name="obj" />.
        /// Supérieure à zéro : cette instance suit <paramref name="obj" /> dans l'ordre de tri.
        /// </returns>
        public int CompareTo(object obj)
        {
            return titre.CompareTo(((Diffusion)obj).titre);
        }
    }

    /// <summary>
    /// Mémorise les informations d'une diffusion de type film : titre, année de diffusion et recette
    /// </summary>
    /// <seealso cref="TestHeritage.Diffusion" />
    [SerializableAttribute]
    public class Film : Diffusion
    {
        /// <summary>
        /// recette du film
        /// </summary>
        private int recette;

        /// <summary>
        /// Initialise une nouvelle diffusion de type film avec son titre, son année de sortie et sa recette
        /// </summary>
        /// <param name="titre">titre du film</param>
        /// <param name="annee">année de sortie du film</param>
        /// <param name="recette">recette du film</param>
        public Film(String titre, int annee, int recette) : base(titre, annee)
        {
            this.recette = recette;
        }

        /// <summary>
        /// Converti l'objet en une chaîne de caractères : année, titre et recette
        /// </summary>
        /// <returns>
        /// Une chaîne de caractères formatée qui représente le film
        /// </returns>
        public override string ToString()
        {
            return base.annee + " " + base.titre + " (recette = " + this.recette + ")";
        }

        /// <summary>
        /// Getter sur la recette du film
        /// </summary>
        /// <returns></returns>
        public int getRecette()
        {
            return this.recette;
        }
    }

    /// <summary>
    /// Mémorise les informations d'une diffusion de type série : titre, année de diffusion et nombre d'épisodes
    /// </summary>
    /// <seealso cref="TestHeritage.Diffusion" />
    [SerializableAttribute]
    public class Serie : Diffusion
    {
        /// <summary>
        /// Nombre d'épisodes de la série
        /// </summary>
        private int nbEpisodes;

        /// <summary>
        /// Initialise une nouvelle diffusion de type série avec son titre, son année de sortie et son nombre d'épisodes
        /// </summary>
        /// <param name="titre">titre de la série</param>
        /// <param name="annee">année de sortie de la série</param>
        /// <param name="nbEpisodes">nombre d'épisodes de la série</param>
        public Serie(String titre, int annee, int nbEpisodes) : base(titre, annee)
        {
            this.nbEpisodes = nbEpisodes;
        }

        /// <summary>
        /// Converti l'objet en une chaîne de caractères : année, titre et nombre d'épisodes
        /// </summary>
        /// <returns>
        /// Une chaîne de caractères formatée qui représente la série
        /// </returns>
        public override string ToString()
        {
            return base.annee + " " + base.titre + " (nb épisodes = " + this.nbEpisodes + ")";
        }

        /// <summary>
        /// Getter sur le nombre d'épisodes de la série
        /// </summary>
        /// <returns></returns>
        public int getNbEpisodes()
        {
            return this.nbEpisodes;
        }
    }

}
