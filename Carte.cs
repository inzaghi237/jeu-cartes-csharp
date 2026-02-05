namespace Tp1Cao;

public struct Carte
{
    public Valeur valeur { get; }
    public Couleur couleur { get; }

    public Carte(Valeur v, Couleur c)
    {
        Valeur = v;
        Couleur = c;
    }

    public override string ToString()
    {
        return $"{valeur} de {couleur}";
    }
}