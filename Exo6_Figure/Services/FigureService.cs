using Exo6_Figure.Classes;

namespace Exo6_Figure.Services;

public class FigureService
{
    private List<Figure> _figures;

    public FigureService()
    {
        _figures = new List<Figure>();
    }

    public void AjouterFigure(Figure figure)
    {
        _figures.Add(figure);
        Console.WriteLine($"\nFigure ajoutée avec succès!");
    }

    public List<Figure> ObtenirToutesFigures()
    {
        return _figures;
    }

    public void AfficherToutesFigures()
    {
        if (_figures.Count == 0)
        {
            Console.WriteLine("\nAucune figure enregistrée.");
            return;
        }

        Console.WriteLine("\n=== Liste des figures ===");
        for (int i = 0; i < _figures.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_figures[i]}");
        }
    }

    public Figure? ObtenirFigure(int index)
    {
        if (index >= 0 && index < _figures.Count)
        {
            return _figures[index];
        }
        return null;
    }

    public void DeplacerFigure(int index, double deltaX, double deltaY)
    {
        var figure = ObtenirFigure(index);
        if (figure != null)
        {
            Console.WriteLine($"\nPosition avant déplacement: {figure.Origine}");
            figure.Deplacement(deltaX, deltaY);
            Console.WriteLine($"Position après déplacement: {figure.Origine}");
            Console.WriteLine("Déplacement effectué avec succès!");
        }
        else
        {
            Console.WriteLine("\nFigure introuvable.");
        }
    }
}

