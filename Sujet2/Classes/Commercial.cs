namespace Sujet2.Classes;

public class Commercial : Salarie
{
    private int _chiffreAffaires;
    private int _commission;
    
    public Commercial() : base()
    {
        _chiffreAffaires = 0;
        _commission = 5;
    }
    
    public Commercial(int matricule, string service, string categorie, string nom, int salaire, int chiffreAffaires, int commission) 
        : base(matricule, service, categorie, nom, salaire)
    {
        _chiffreAffaires = chiffreAffaires;
        _commission = commission;
    }
    
    public int ChiffreAffaires
    {
        get => _chiffreAffaires;
        set => _chiffreAffaires = value;
    }

    public int Commission
    {
        get => _commission;
        set => _commission = value;
    }

    public override void SalaireAnnuel()
    {
        int salaireAnnuel = (Salaire + (_chiffreAffaires * _commission / 100)) * 12;
        Console.WriteLine($"Le salaire annuel du commercial {Nom} est de : {salaireAnnuel} euros.");
    }

    public override string ToString()
    {
        return
            $"Je suis un commercial, mon chiffre d'affaires est de {_chiffreAffaires} euros et ma commission est de {_commission}%";
    }
}