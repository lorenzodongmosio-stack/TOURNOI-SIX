using System.Collections.Generic;

namespace MesCompetitions
{
    public class Competition
    {
        private string nom;
        private List<Joueur> joueurs;

        public Competition(string nom)
        {
            this.nom = nom;
            this.joueurs = new List<Joueur>();
        }

        public void AjouterJoueur(Joueur j)
        {
            joueurs.Add(j);
        }

        public override string ToString()
        {
            string result = "Compétition : " + nom + "\n";
            foreach (Joueur j in joueurs)
            {
                result += j.ToString() + "\n---\n";
            }
            return result;
        }
    }
}