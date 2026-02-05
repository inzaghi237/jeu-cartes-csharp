namespace Tp1Cao;

public class PaireDeCartes
{
    private List<Carte> cartes ;

    

    public PaireDeCartes()
    {
        cartes = new List<Carte>();
        foreach (Couleur couleur in Enum.GetValues(typeof(Couleur)))
        {
            foreach (Valeur valeur in Enum.GetValues(typeof(Valeur)) )
            {
                cartes.Add(new Carte(valeur, couleur));
            }
        }
    }

    public void melanger()
    {
        var random = new Random();
        cartes = cartes.OrderBy(r => random.Next()).ToList();
        
    }
    
    public List<Carte> Distribuer(int nb) {
        List<Carte> temp = new List<Carte>();
        temp.Add(cartes.GetRange(0, nb);
        cartes.RemoveRange(0, nb);
        return temp;
    }

}