namespace Exo6_Figure.Classes;

public class Rectangle : Figure
{
    public double Longueur { get; set; }
    public double Largeur { get; set; }

    public Rectangle(Point origine, double longueur, double largeur) : base(origine)
    {
        Longueur = longueur;
        Largeur = largeur;
    }

    public double CalculerAire()
    {
        return Longueur * Largeur;
    }

    public double CalculerPerimetre()
    {
        return 2 * (Longueur + Largeur);
    }

    public override string ToString()
    {
        return $"Rectangle - Origine: {Origine}, Longueur: {Longueur}, Largeur: {Largeur}, Aire: {CalculerAire()}, Périmètre: {CalculerPerimetre()}";
    }
}

