namespace Exo5_Compte_Bancaire.Classes;

using Exo5_Compte_Bancaire.Enum;

public class Operation
{
   private int Numero { get; set; } = 0;
   public double Montant { get; set; } = 0;
   public EnumStatus Status { get; set; }
}