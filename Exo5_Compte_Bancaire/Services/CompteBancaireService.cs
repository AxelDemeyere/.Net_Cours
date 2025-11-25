namespace Exo5_Compte_Bancaire.Services;
using Classes;

public class CompteBancaireService
{
    public static void 
        CreateCompte(string typeCompte)
    {
        if (typeCompte == "payant")
        {
            Client.Comptes.Add(new ComptePayant());
        }
        else if (typeCompte == "epargne")
        {
            Client.Comptes.Add(new CompteEpargne());
        }
        else if (typeCompte == "courant")
        {
            Client.Comptes.Add(new CompteCourant());
        }
        else
        {
            throw new ArgumentException("Type de compte inconnu");
        }
    }
    
}