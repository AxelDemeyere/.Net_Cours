namespace Exo5_Compte_Bancaire.Classes;

public class Client
{
    public string Nom { get; set; } = "Nom par défaut";
    public string Prenom { get; set; } = "Prénom par défaut";
    public int Identifiant { get; set; } = 0;
    public int Telephone { get; set; } = 0;
    public static List<CompteBancaire> Comptes { get; set; } = new List<CompteBancaire>();
    
    public Client() {}
    public Client(string nom, string prenom, int identifiant, int telephone)
    {
        Nom = nom;
        Prenom = prenom;
        Identifiant = identifiant;
        Telephone = telephone;
    }
}