namespace MesCompetitions
{
    public class Equipe
    {
        private string nom;
        private Joueur joueur1;
        private Joueur joueur2;
        private Joueur joueur3;
        private Joueur joueur4;
        private Joueur joueur5;
        private Joueur joueur6;
        private bool laCompete;

        public Equipe(string nom, Joueur j1, Joueur j2, Joueur j3,
                      Joueur j4, Joueur j5, Joueur j6)
        {
            this.nom = nom;
            this.joueur1 = j1;
            this.joueur2 = j2;
            this.joueur3 = j3;
            this.joueur4 = j4;
            this.joueur5 = j5;
            this.joueur6 = j6;
            this.laCompete = false;
        }

        public string GetNom()
        {
            return nom;
        }

        public bool GetLaCompete()
        {
            return laCompete;
        }

        public override string ToString()
        {
            return "Equipe : " + nom + "\n" +
                   joueur1.ToString() + "\n---\n" +
                   joueur2.ToString() + "\n---\n" +
                   joueur3.ToString() + "\n---\n" +
                   joueur4.ToString() + "\n---\n" +
                   joueur5.ToString() + "\n---\n" +
                   joueur6.ToString();
        }
    }
}