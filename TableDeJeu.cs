namespace Tp1Cao;

public class TableDeJeu
{
    private PaireDeCartes cartes { get; set; };
    public PileDeDepot depot { get; set; };
    public PileDePioche pioche { get; set; };

    public TableDeJeu(List<Joueur> joueurs, int nbCarte)
    {
        cartes = new PaireDeCartes();
        cartes.melanger();

        foreach (var j in joueurs)
        {
            foreach (var c in cartes.Distribuer(nbCarte))
            {
                j.ajouterCarte(c);
            }
        }

        depot = new PileDeDepot();
        depot.ajouterCarte(cartes.Distribuer(1)[0]);
        pioche = new PileDePioche(PaireDeCartes);
    }

    public void Miseajour()
    {
        if (pioche.count == 0)
        {
            pioche.reinitialiser(depot.reinitialiser());
        }

    }

    public Carte dessusDepot()
    {
        return depot.carteDuDessus;
    }



}