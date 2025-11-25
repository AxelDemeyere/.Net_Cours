namespace Exo5_Compte_Bancaire.IHM;

public class Ihm
{
    public static void Start()
    {
        Console.WriteLine("""
                          ====== Menu Principal ======
                          1. Lister les comptes bancaires
                          2. Créer un nouveau compte bancaire
                          3. Effectuer un dépot
                          4. Effectuer un retrait
                          5. Afficher les opérations et le solde d'un compte
                          6. Quitter
                          =============================
                          
                          Faites votre choix :
                          """);
    }
}