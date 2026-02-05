namespace Tp1Cao;

public class PileDePioche
{
    private Stack<Carte> pileDePioche;

    public PileDePioche(PaireDeCartes paireDeCartes)
    {
        pileDePioche = new Stack<Carte>(paireDeCartes.melangerEtRecuperer());
    }

    public Carte piocherCarte()
    {
        if (pileDePioche.Count == 0)
        {
            throw new InvalidOperationException("pile de pioche vide");
        }

        return pileDePioche.Pop();
    }

    public void reinitialiser(List­<Carte> list)
    {
        var random = new Random();
        list = list.OrderBy(r => random.Next()).ToList();
        list.foreach (c => pileDePioche.Push(c));
        
    }

    public int count => pileDePioche.Count;
}