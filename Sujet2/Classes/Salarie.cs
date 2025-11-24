namespace Sujet2.Classes;

public class Salarie
{
    public Salarie()
    {
        _matricule = 0;
        _service = "Informatique";
        _categorie = "A";
        _nom = "Dupont";
        _salaire = 3000;
        
        _nbSalaries++;
        _totalSalaire += _salaire;
    }
    public Salarie(int matricule, string service, string categorie, string nom, int salaire)
    {
        _matricule = matricule;
        _service = service;
        _categorie = categorie;
        _nom = nom;
        _salaire = salaire;
        
        _nbSalaries++;
        _totalSalaire += _salaire;
    }

    private static int _totalSalaire = 0;
    private static int _nbSalaries = 0;
    private int _matricule;
    private string _service;
    private string _categorie;
    private string _nom;
    private int _salaire;
    
    public int Matricule
    {
        get => _matricule;
        set => _matricule = value;
    }
    public string Service
    {
        get => _service;
        set => _service = value;
    }

    public string Categorie
    {
        get => _categorie;
        set => _categorie = value;
    }
    public string Nom
    {
        get => _nom;
        set => _nom = value;
    }

    public int Salaire
    {
        get => _salaire;
        set => _salaire = value;
    }

    public virtual void SalaireAnnuel()
    {
        int salaireAnnuel = _salaire * 12;
        Console.WriteLine($"Le salaire annuel de {_nom} est de {salaireAnnuel} euros.");
    }
    
    public static void TotalSalaries()
    {
        Console.WriteLine($"Le nombre total de salariés est de {_nbSalaries}.");
    }

    public static void TotalDesSalaires()
    {
        Console.WriteLine($"Le total des salaires est de {_totalSalaire * 12} euros.");
    }
    

    
    
}