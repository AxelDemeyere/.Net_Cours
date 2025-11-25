using Exo6_Figure.Interfaces;

namespace Exo6_Figure.Classes;

public abstract class Figure : IDeplacable
{
    public Point Origine { get; set; }

    protected Figure(Point origine)
    {
        Origine = origine;
    }

    public virtual void Deplacement(double deltaX, double deltaY)
    {
        Origine.PosX += deltaX;
        Origine.PosY += deltaY;
    }

    public abstract override string ToString();
}

