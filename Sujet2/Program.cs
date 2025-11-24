using Sujet2.Classes;
Salarie salarie1 = new Salarie(123, "Comptabilite", "B", "Martin", 3500);
Salarie salarie2 = new Salarie(456, "Ressources Humaines", "C", "Durand", 4000);
Salarie salarie3 = new Salarie(789, "Informatique", "A", "Bernard", 4500);

salarie1.SalaireAnnuel();
salarie2.SalaireAnnuel();
salarie3.SalaireAnnuel();

Salarie.TotalDesSalaires();
Salarie.TotalSalaries();
