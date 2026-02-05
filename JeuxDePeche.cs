using System.Drawing;

namespace Tp1Cao;

public class JeuxDePeche
{
    private TableDeJeu tabledejeu;
    private int index;
    private int mod;
    private List<Joueur> joueurs;
    private Boolean actif;


    public JeuxDePeche(List<Joueur> j, int nb)
    {
        var random = new Random();
        j = j.OrderBy(r => random.Next()).ToList();
        joueurs = j;
        tabledejeu = new TableDeJeu(j, nb);
        index = 0;
        mod = j.Count;
        actif = true;
    }

    public static void avancer(int p)
    {
        p = p + 1;
        p = p % this.mod;
    }

    public static void reculer(int p)
    {
        p = p - 1;
        p = p % this.mod;
    }

    public delegate void Mydeleg(int p);

    public void Lancer()
    {
        Mydeleg suivant = avancer;
        Couleur color = Couleur.Trefle; 
        Console.WriteLine("    ... L ordre de passation est le suivant: ");
        for (int i = 0; i < mod; i++)
        {
            Console.Write(" numero {0} {1}    ", i + 1, joueurs[i].prenom);
        }

        Console.WriteLine("    .......... Debut de la partie...........\n\n");
        Console.WriteLine(" - La carte du dessus est {0} ", tabledejeu.dessusDepot().ToString());

        do
        {
            var carteajouer = tabledejeu.dessusDepot();
            if (carteajouer.valeur == Valeur.Valet)
            {
                joueurs[index].jouerCouleur(color, tabledejeu.depot, tabledejeu.pioche);

            }

            else if (carteajouer.valeur == Valeur.Dix)
            {
                if (suivant == avancer)
                {
                    suivant = reculer;
                }
                else
                {
                    suivant = avancer;
                }
                suivant(index);
                suivant(index);
                joueurs[index].jouerCarte(tabledejeu.dessusDepot, tabledejeu.depot, tabledejeu.pioche);
            }
            else
            {
                var retour = joueurs[index].jouerCouleur(color, tabledejeu.depot, tabledejeu.pioche);
                if (retour != 0)
                {
                    color = retour;
                }
                suivant(index);
            }

            if (joueurs[index].pointTotal == 0)
            {
                Console.WriteLine("\n\n      -=--=---=--- {0} a gagne la partie !!!!", joueurs[index].prenom);
                joueurs.foreach (var item in joueurs)
                {
                    Console.WriteLine("      -=--=---{0} finit avec {1} points !!!!", item.prenom, item.pointTotal);
                }
                actif = false;
            }
            tabledejeu.Miseajour;
            suivant(index);

        } while (actif == true);

    }


}