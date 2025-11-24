namespace Sujet2.Services;

using Classes;

public class CommercialService
{
    public static Commercial CreateCommercial()
    {
        Console.WriteLine("Entrez le matricule du commercial :");
        int matricule = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Entrez le service du commercial :");
        string service = Console.ReadLine() ?? "";

        Console.WriteLine("Entrez la catégorie du commercial :");
        string categorie = Console.ReadLine() ?? "";

        Console.WriteLine("Entrez le nom du commercial :");
        string nom = Console.ReadLine() ?? "";

        Console.WriteLine("Entrez le salaire du commercial :");
        int salaire = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Entrez le chiffre d'affaires du commercial :");
        int chiffreAffaires = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("Entrez le taux de commission du commercial (en pourcentage) :");
        int tauxCommission = int.Parse(Console.ReadLine() ?? "0");

        return new Commercial(matricule, service, categorie, nom, salaire, chiffreAffaires, tauxCommission);
    }

}