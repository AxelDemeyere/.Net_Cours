using Exo5_Compte_Bancaire.IHM;
using Exo5_Compte_Bancaire.Services;

namespace Exo5_Compte_Bancaire;

public class Program
{
    public static void Main(string[] args)
    {
        Ihm.Start();
        string? choix = Console.ReadLine();

        while (choix != "6")
        {
            switch (choix)
            {
                case "1":
                    ClientService.AfficherComptes();
                    break;
                case "2":
                    ClientService.AjouterCompte();
                    break;
                case "3":
                    ClientService.EffectuerDepot();
                    break;
                case "4":
                    ClientService.EffectuerRetrait();
                    break;
                case "5":
                    ClientService.AfficherOperations();
                    break;
                default:
                    Console.WriteLine("Choix invalide. Veuillez réessayer.");
                    break;
            }

            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
            Console.Clear();
            Ihm.Start();
            choix = Console.ReadLine();
        }

        Console.WriteLine("Au revoir !");
    }
}