namespace Sujet3.Classes;

public class Pendu
{
    private string _motADeviner;
    private char[] _etatActuel;
    private int _tentativesRestantes;
    
    public Pendu(string motADeviner, int tentatives)
    {
        _motADeviner = motADeviner.ToUpper();
        _tentativesRestantes = tentatives;
        _etatActuel = new string('*', motADeviner.Length).ToCharArray();
    }
    
    public bool DevinerLettre(char lettre)
    {
        lettre = char.ToUpper(lettre);
        bool trouve = false;

        for (int i = 0; i < _motADeviner.Length; i++)
        {
            if (_motADeviner[i] == lettre)
            {
                _etatActuel[i] = lettre;
                trouve = true;
            }
        }

        if (!trouve)
        {
            _tentativesRestantes--;
        }

        return trouve;
    }
    
    public void AfficherEtat()
    {
        Console.WriteLine("Mot actuel: " + new string(_etatActuel));
        Console.WriteLine("Tentatives restantes: " + _tentativesRestantes);
    }
    
    public bool EstGagne()
    {
        return new string(_etatActuel) == _motADeviner;
    }
    
    public bool EstPerdu()
    {
        return _tentativesRestantes <= 0;
    }
}