using Sujet2.Services;

namespace Sujet2.IHM;

public class CreateSalarie
{
    public static void CreateNewSalarie()
    {
        Console.WriteLine("""
                          
                          ======= Ajouter un employé =======
                          Voulez vous créer un salarié ou un commercial ?
                          1. Salarié
                          2. Commercial
                          ==================================
                          
                          Entrez votre choix :
                          """);
        
        string choix = Console.ReadLine() ?? "0";
        
        switch (choix)
        {
            case "1":
                Console.WriteLine("Création d'un salarié...");
                SalarieService.CreateSalarie();
                break;
            case "2":
                Console.WriteLine("Création d'un commercial...");
                CommercialService.CreateCommercial();
                
                break;
            default:
                Console.WriteLine("Choix invalide. Retour au menu principal.");
                break;
        }
    }
    
    
    
    
    
    
}