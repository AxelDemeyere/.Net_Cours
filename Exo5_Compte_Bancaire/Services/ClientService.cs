using Exo5_Compte_Bancaire.Classes;

namespace Exo5_Compte_Bancaire.Services;

public class ClientService
{
    public static void AfficherComptes()
    {
        var comptes = Client.Comptes;
        
        if (comptes.Count == 0)
        {
            Console.WriteLine("Aucun compte bancaire trouvé.");
            return;
        }
        
        Console.WriteLine("=== Liste des comptes bancaires ===\n");
        
        foreach (var compte in comptes)
        {
            string typeCompte = compte switch
            {
                ComptePayant => "Compte Payant",
                CompteEpargne => "Compte Épargne",
                CompteCourant => "Compte Courant",
                _ => "Type inconnu"
            };
            Console.WriteLine($"""
                                -----------------------------------
                                Type: {typeCompte}
                                Client: {compte.Client.Prenom} {compte.Client.Nom}
                                Solde: {compte.Solde:C}
                                Nombre d'opérations: {compte.Operations.Count}
                                -----------------------------------
                                """);
        }
    }
    
    public static void AfficherOperations()
    {
        var comptes = Client.Comptes;
        
        if (comptes.Count == 0)
        {
            Console.WriteLine("Aucun compte bancaire trouvé.");
            return;
        }
        
        Console.WriteLine("=== Liste des opérations pour chaque compte bancaire ===\n");
        
        foreach (var compte in comptes)
        {
            string typeCompte = compte switch
            {
                ComptePayant => "Compte Payant",
                CompteEpargne => "Compte Épargne",
                CompteCourant => "Compte Courant",
                _ => "Type inconnu"
            };
            Console.WriteLine($"""
                                -----------------------------------
                                Type: {typeCompte}
                                Client: {compte.Client.Prenom} {compte.Client.Nom}
                                Solde: {compte.Solde:C}
                                Opérations:
                                
                                """);
            
            if (compte.Operations.Count == 0)
            {
                Console.WriteLine("Aucune opération trouvée pour ce compte.\n");
                Console.WriteLine("-----------------------------------");
                continue;
            }
            
            foreach (var operation in compte.Operations)
            {
                string typeOperation = operation.Status == Enum.EnumStatus.Depot ? "Dépôt" : "Retrait";
                Console.WriteLine($"  • {typeCompte} - {typeOperation}: {operation.Montant:C}");
            }
            Console.WriteLine("-----------------------------------");
        }
    }
    
    public static void AjouterCompte()
    {
        Console.WriteLine("""
                          ===== Création de compte bancaire =====
                          1. Créer un compte courant
                          2. Créer un compte épargne
                          3. Créer un compte payant
                          0. Retour au menu principal
                          ========================================
                          
                          Faites votre choix :
                          """);
        
        string? choix = Console.ReadLine();
        switch (choix) 
        {
            case "0":
                return;
            case "1": CompteBancaireService.CreateCompte("courant");
                break;
            case "2": CompteBancaireService.CreateCompte("epargne");
                break;
            case "3": CompteBancaireService.CreateCompte("payant");
                break;
            default:
                Console.WriteLine("Choix invalide. Retour au menu principal.");
                return;
        }
    }

    public static void EffectuerDepot()
    {
        if (Client.Comptes.Count == 0)
        {
            Console.WriteLine("Aucun compte disponible. Veuillez d'abord créer un compte.");
            return;
        }

        Console.WriteLine("=== Effectuer un dépôt ===\n");
        Console.WriteLine("Comptes disponibles :");
        
        for (int i = 0; i < Client.Comptes.Count; i++)
        {
            var compte = Client.Comptes[i];
            string typeCompte = compte switch
            {
                ComptePayant => "Compte Payant",
                CompteEpargne => "Compte Épargne",
                CompteCourant => "Compte Courant",
                _ => "Type inconnu"
            };
            Console.WriteLine($"{i + 1}. {typeCompte} - Client: {compte.Client.Prenom} {compte.Client.Nom} - Solde: {compte.Solde:C}");
        }
        
        Console.Write("\nSélectionnez le numéro du compte (0 pour annuler) : ");
        if (!int.TryParse(Console.ReadLine(), out int choixCompte) || choixCompte < 0 || choixCompte > Client.Comptes.Count)
        {
            Console.WriteLine("Choix invalide.");
            return;
        }
        
        if (choixCompte == 0)
        {
            Console.WriteLine("Opération annulée.");
            return;
        }
        
        var compteSelectionne = Client.Comptes[choixCompte - 1];
        
        Console.Write("Montant à déposer : ");
        if (!double.TryParse(Console.ReadLine(), out double montant) || montant <= 0)
        {
            Console.WriteLine("Montant invalide. Le montant doit être positif.");
            return;
        }
        
        var operation = new Operation
        {
            Montant = montant,
            Status = Enum.EnumStatus.Depot
        };
        
        OperationService operationService = new();
        operationService.EffectuerOperation(compteSelectionne, operation);
        
        Console.WriteLine($"Dépôt de {montant:C} effectué avec succès.");
        Console.WriteLine($"Nouveau solde : {compteSelectionne.Solde:C}");
    }

    public static void EffectuerRetrait()
    {
        if (Client.Comptes.Count == 0)
        {
            Console.WriteLine("Aucun compte disponible. Veuillez d'abord créer un compte.");
            return;
        }

        Console.WriteLine("=== Effectuer un retrait ===\n");
        Console.WriteLine("Comptes disponibles :");
        
        for (int i = 0; i < Client.Comptes.Count; i++)
        {
            var compte = Client.Comptes[i];
            string typeCompte = compte switch
            {
                ComptePayant => "Compte Payant",
                CompteEpargne => "Compte Épargne",
                CompteCourant => "Compte Courant",
                _ => "Type inconnu"
            };
            Console.WriteLine($"{i + 1}. {typeCompte} - Client: {compte.Client.Prenom} {compte.Client.Nom} - Solde: {compte.Solde:C}");
        }
        
        Console.Write("\nSélectionnez le numéro du compte (0 pour annuler) : ");
        if (!int.TryParse(Console.ReadLine(), out int choixCompte) || choixCompte < 0 || choixCompte > Client.Comptes.Count)
        {
            Console.WriteLine("Choix invalide.");
            return;
        }
        
        if (choixCompte == 0)
        {
            Console.WriteLine("Opération annulée.");
            return;
        }
        
        var compteSelectionne = Client.Comptes[choixCompte - 1];
        
        Console.Write("Montant à retirer : ");
        if (!double.TryParse(Console.ReadLine(), out double montant) || montant <= 0)
        {
            Console.WriteLine("Montant invalide. Le montant doit être positif.");
            return;
        }
        
        if (compteSelectionne.Solde < montant)
        {
            Console.WriteLine($"Solde insuffisant. Solde disponible : {compteSelectionne.Solde:C}");
            return;
        }
        
        // Créer une opération de retrait
        var operation = new Operation
        {
            Montant = montant,
            Status = Exo5_Compte_Bancaire.Enum.EnumStatus.Retrait
        };
        
        OperationService operationService = new();
        operationService.EffectuerOperation(compteSelectionne, operation);
        
        Console.WriteLine($"Retrait de {montant:C} effectué avec succès.");
        Console.WriteLine($"Nouveau solde : {compteSelectionne.Solde:C}");
    }
}