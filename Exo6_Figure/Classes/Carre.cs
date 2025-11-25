namespace Exo6_Figure.Classes;

public class Carre : Figure
{
    public double Cote { get; set; }

    public Carre(Point origine, double cote) : base(origine)
    {
        Cote = cote;
    }

    public double CalculerAire()
    {
        return Cote * Cote;
    }

    public double CalculerPerimetre()
    {
        return 4 * Cote;
    }

    public override string ToString()
    {
        return $"Carré - Origine: {Origine}, Côté: {Cote}, Aire: {CalculerAire()}, Périmètre: {CalculerPerimetre()}";
    }
}

