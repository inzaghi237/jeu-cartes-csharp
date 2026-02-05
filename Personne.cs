namespace Tp1Cao;

public class Personne
{
    public string nom { get; set; }
    public string prenom { get; set; }
    public Guid id { get; set; }
    

    public Personne(string nom, string prenom)
    {
        this.nom = nom;
        this.prenom = prenom;
        id = Guid.NewGuid();
    }

    
}