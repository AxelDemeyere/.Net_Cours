using Sujet4.Classes;

Boolean continuer = true;

while (continuer)
{
    Console.Write("Entrez la capacité du réservoir d'eau (en litres): ");
    double capacite = double.Parse(Console.ReadLine() ?? "0");

    Console.Write("Entrez le poids à vide du réservoir (en kg): ");
    double poidsVide = double.Parse(Console.ReadLine() ?? "0");

    WaterTank reservoir = new WaterTank(capacite, poidsVide);

    bool gestionReservoir = true;

    while (gestionReservoir)
    {
        Console.WriteLine("\nOptions:");
        Console.WriteLine("1. Remplir le réservoir");
        Console.WriteLine("2. Vider le réservoir");
        Console.WriteLine("3. Afficher le volume actuel et le poids total");
        Console.WriteLine("4. Quitter la gestion du réservoir");
        Console.Write("Choisissez une option (1-4): ");
        string choix = Console.ReadLine() ?? "";

        switch (choix)
        {
            case "1":
                Console.Write("Entrez le volume à ajouter (en litres): ");
                double volumeRemplir = double.Parse(Console.ReadLine() ?? "0");
                reservoir.Fill(volumeRemplir);
                break;
            case "2":
                Console.Write("Entrez le volume à retirer (en litres): ");
                double volumeVider = double.Parse(Console.ReadLine() ?? "0");
                reservoir.Drain(volumeVider);
                break;
            case "3":
                Console.WriteLine($"Volume actuel: {reservoir.GetCurrentVolume()} litres");
                Console.WriteLine($"Poids total: {reservoir.GetTotalWeight()} kg");
                Console.WriteLine($"Volume total d'eau dans tous les réservoirs: {WaterTank.GetTotalWaterVolume()} litres");
                break;
            case "4":
                gestionReservoir = false;
                break;
            default:
                Console.WriteLine("Option invalide. Veuillez réessayer.");
                break;
        }
    }

    Console.Write("Voulez-vous gérer un autre réservoir? (o/n): ");
    string reponse = Console.ReadLine() ?? "n";
    continuer = reponse.ToLower() == "o";
    
    
}

