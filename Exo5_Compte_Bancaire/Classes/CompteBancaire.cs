namespace Exo5_Compte_Bancaire.Classes;

public abstract class CompteBancaire
{
    public double Solde { get; set; } = 0;
    public Client Client { get; set; } = new Client("Demeyere", "Axel", 1, 0623747320);
    public List<Operation> Operations { get; set; } = new List<Operation>();

}