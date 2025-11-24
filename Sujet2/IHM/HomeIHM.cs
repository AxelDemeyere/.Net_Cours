namespace Sujet2.IHM;

public class HomeIHM
{
    public static void AfficherMenu()
    {
        Console.WriteLine("""
                          
                          ======= Gestion des employés =======
                          1. Ajouter un employé
                          2. Afficher le total des salaires
                          3. Rechercher un employé
                          0. Quitter
                          ====================================

                          Entrez votre choix :
                          
                          """);
    }
}