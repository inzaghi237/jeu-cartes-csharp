using System.Reflection.Metadata.Ecma335;

namespace Tp1Cao;

public class Joueur : Personne
{
    public List<Carte> main { get; set; }
    private Random random = new Random();

    public Joueur(string nom, string prenom) : base(nom, prenom)
    {
        main = new List<Carte>();
    }

    public void ajouterCarte( Carte card)
    {
        
        main.Add(card);
        
    }

    public Void jouerCarte(Carte carte, PileDeDepot depot, PileDePioche pioche)
    {
        List<Carte> temp = List<Carte>();
        Carte tp;
        if (carte.valeur == Valeur.Sept)
        {
            for (int i = 0; i < this.main.Count; i++)
            {
                if (this.main[i].valeur == Valeur.Sept)
                {
                    depot.ajouterCarte(main[i]);
                    Console.WriteLine(" -=-- {0} a joue {1} ", prenom, main[i].ToString);
                    main.RemoveAt(i);
                    
                    return 0;
                }
            }
            main.Add(pioche.piocherCarte);
            main.Add(pioche.piocherCarte);
            Console.WriteLine(" -=-- {0} a pique 02 cartes ", prenom);
            return 0;

        }
        else if(carte.valeur == Valeur.As)
        {
            Console.WriteLine(" -=-- {0} est bloque pour ce tour ", prenom);
            return 0;
        }
        else
        {
            temp = this.main.Where(c => c.Valeur == dessusCarte.Valeur || c.Couleur == dessusCarte.Couleur || c.Valeur == Valeur.Valet);
            Random rnd = new Random();
            if(temp.Count != 0)
            {
                int randIndex = rnd.Next(temp.Count);
                depot.ajouterCarte(temp[randIndex]);
                main.Remove(temp[randIndex]);

                
                if (temp[randIndex] == Valeur.Valet)
                {
                    var max = 0;
                    Couleur color;
                    foreach (Couleur couleur in Enum.GetValues(typeof(Couleur)))
                    {
                        if(main.Count(c => c.Couleur == color) > max)
                        {
                            color = couleur;
                        } 
                    }
                    Console.WriteLine(" -=-- {0} a joue {1} et a commande {2} ", prenom, temp[randIndex].ToString, color);
                    return color;
                    
                }
                Console.WriteLine(" -=-- {0} a joue {1} ", prenom, temp[randIndex].ToString);
                return 0;
            }
            main.Add(pioche.piocherCarte);
            Console.WriteLine(" -=-- {0} a pioche une carte ", prenom);
            return 0;

        }

        

    }


    public Carte jouerCouleur(Couleur color, PileDeDepot depot, PileDePioche pioche)
    {
        var temp = this.main.Where(c => c.Couleur == color);
        temp = this.main.Where(c => c.Couleur == dessusCarte.Couleur || c.Valeur == Valeur.Valet);
        Random rnd = new Random();
        if (temp.Count != 0)
        {
            int randIndex = rnd.Next(temp.Count);
            depot.ajouterCarte(temp[randIndex]);
            main.Remove(temp[randIndex]);
            if (temp[randIndex] == Valeur.Valet)
            {
                var max = 0;
                Couleur color;
                foreach (Couleur couleur in Enum.GetValues(typeof(Couleur)))
                {
                    if (main.Count(c => c.Couleur == color) > max)
                    {
                        color = couleur;
                    }
                }
                Console.WriteLine(" -=-- {0} a joue {1} et a commande {2} ", prenom, temp[randIndex].ToString, color);
                return color;

            }
            Console.WriteLine(" -=-- {0} a joue {1} ", prenom, temp[randIndex].ToString);
            return 0;
        }
        main.Add(pioche.piocherCarte);
        Console.WriteLine(" -=-- {0} a pioche une carte ", prenom);
        return 0;

    }


    public Carte strategieJeu()
    {
        return main.OrderByDescending(c => pointCarte(c)).First();
    }


    static private int pointCarte(Carte carte)
    {
        switch (carte.Valeur)
        {
            case Valeur.As: return 11;
            case Valeur.Roi: return 2;
            case Valeur.Dame: return 2;
            case Valeur.Valet: return 2;
            default: return (int)carte.Valeur;
        }
    }

    public int pointTotal()
    {
         return main.Sum(c => pointCarte(c));
        
    }

    

  
}
