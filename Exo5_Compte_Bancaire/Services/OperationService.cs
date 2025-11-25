using Exo5_Compte_Bancaire.Enum;

namespace Exo5_Compte_Bancaire.Services;

using Classes;

public class OperationService
{
    public void EffectuerOperation(CompteBancaire compte, Operation operation)
    {
        compte.Operations.Add(operation);
        if (operation.Status == EnumStatus.Depot)
        {
            compte.Solde += operation.Montant;
        }
        else if (operation.Status == EnumStatus.Retrait)
        {
            compte.Solde -= operation.Montant;
        }
    }
    
}