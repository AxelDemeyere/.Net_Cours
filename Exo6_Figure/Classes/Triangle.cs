namespace Exo6_Figure.Classes;

public class Triangle : Figure
{
    public double Base { get; set; }
    public double Hauteur { get; set; }

    public Triangle(Point origine, double baseTriangle, double hauteur) : base(origine)
    {
        Base = baseTriangle;
        Hauteur = hauteur;
    }

    public double CalculerAire()
    {
        return (Base * Hauteur) / 2;
    }

    public double CalculerPerimetre()
    {
        // Pour un triangle isocèle, calcul des côtés égaux
        double coteEgal = Math.Sqrt((Base / 2) * (Base / 2) + Hauteur * Hauteur);
        return Base + 2 * coteEgal;
    }

    public override string ToString()
    {
        return $"Triangle Isocèle - Origine: {Origine}, Base: {Base}, Hauteur: {Hauteur}, Aire: {CalculerAire()}, Périmètre: {CalculerPerimetre():F2}";
    }
}

