using Sujet2.Classes;
using Sujet2.IHM;

Boolean continuer = true;

while (continuer)
{
    HomeIHM.AfficherMenu();
    string choix = Console.ReadLine() ?? "0";

    switch (choix)
    {
        case "1" : CreateSalarie.CreateNewSalarie(); break;
        case "2" : Salarie.TotalDesSalaires(); break;
        case "3": SearchSalarie.SearchByMatricule(); break;
        
        default:
            continuer = false;
            break;
    }
}