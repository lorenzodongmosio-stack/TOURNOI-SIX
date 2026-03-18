namespace MesCompetitions
{
    public class Joueur
    {
        private string nom;
        private string poste;
        private bool blesse;

        public Joueur(string nom, string poste)
        {
            this.nom = nom;
            this.poste = poste;
            this.blesse = false;
        }

        public bool GetBlesse()
        {
            return blesse;
        }

        public string GetNom()
        {
            return nom;
        }

        public void SetBlesse(bool blesse)
        {
            this.blesse = blesse;
        }

        public override string ToString()
        {
            return "Nom : " + nom +
                   "\nPoste : " + poste +
                   "\nBlessé : " + (blesse ? "Blessé" : "En Forme");
        }
    }
}

