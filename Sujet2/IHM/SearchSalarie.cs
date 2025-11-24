using Sujet2.Services;
using Sujet2.Classes;

namespace Sujet2.IHM;

public class SearchSalarie
{
    public static void SearchByMatricule()
    {
        Console.WriteLine("Veuillez entrer le matricule de l'employé à rechercher :");
        int matricule = int.Parse(Console.ReadLine() ?? "0");
        
        Salarie salarie = SalarieService.findSalarieByMatricule(matricule);
        
        if (salarie != null)
        {
            Console.WriteLine("\n=== Employé trouvé ===");
            Console.WriteLine($"Matricule : {salarie.Matricule}");
            Console.WriteLine($"Nom : {salarie.Nom}");
            Console.WriteLine($"Service : {salarie.Service}");
            Console.WriteLine($"Catégorie : {salarie.Categorie}");
            Console.WriteLine($"Salaire : {salarie.Salaire}€");
            Console.WriteLine("======================\n");
        }
        else
        {
            Console.WriteLine("\n❌ Aucun employé trouvé avec ce matricule.\n");
        }
    }
}