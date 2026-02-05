namespace Tp1Cao;

public class PileDeDepot
{
    private Stack<Carte> pileDepot;

    public PileDeDepot()
    {
        pileDepot = new Stack<Carte>();
    }

    public void ajouterCarte(Carte carte)
    {
        pileDepot.Push(carte);
    }

    public Carte carteDuDessus()
    {
        return pileDepot.Peek();
    }

    public List­<Carte> reinitialiser()
    {
      
        List­<Carte> temp = new List­<Carte>();

        for(int i=0; i< pileDepot.Count; i++)
        {
            temp.Add(pileDepot.Pop());
        }
        pileDepot.Push(temp[0])
        return (1, temp.Count);
    }
    
    public int count => pileDepot.Count;
}