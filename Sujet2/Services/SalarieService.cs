namespace Sujet2.Services;

using Classes;

public class SalarieService
{
    static List<Salarie> salariesList = new List<Salarie>
    {
        new Salarie(1, "Informatique", "A", "Dupont", 3000),
        new Salarie(2, "RH", "B", "Durand", 2500),
        new Salarie(3, "Comptabilité", "A", "Martin", 3200)
    };
    public static Salarie CreateSalarie()
    {
        Console.WriteLine("Entrez le matricule de l'employé :");
        int matricule = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Entrez le service de l'employé :");
        string service = Console.ReadLine() ?? "";

        Console.WriteLine("Entrez la catégorie de l'employé :");
        string categorie = Console.ReadLine() ?? "";

        Console.WriteLine("Entrez le nom de l'employé :");
        string nom = Console.ReadLine() ?? "";

        Console.WriteLine("Entrez le salaire de l'employé :");
        int salaire = int.Parse(Console.ReadLine() ?? "0");

        salariesList.Add(new Salarie (matricule, service, categorie, nom, salaire));
        return new Salarie(matricule, service, categorie, nom, salaire);
    }
    
    public static Salarie findSalarieByMatricule(int matricule)
    {
        foreach (var salarie in salariesList)
        {
            if (salarie.Matricule == matricule)
            {
                return salarie;
            }
        }
        return null;
    }
}