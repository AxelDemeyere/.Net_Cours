using Exo6_Figure.Classes;
using Exo6_Figure.Services;

namespace Exo6_Figure.IHM;

public class MenuPrincipal
{
    private readonly FigureService _figureService;

    public MenuPrincipal()
    {
        _figureService = new FigureService();
    }

    public void Afficher()
    {
        bool continuer = true;

        while (continuer)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║   GESTION DES FIGURES GÉOMÉTRIQUES    ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.WriteLine("\n1. Créer un Carré");
            Console.WriteLine("2. Créer un Rectangle");
            Console.WriteLine("3. Créer un Triangle Isocèle");
            Console.WriteLine("4. Afficher toutes les figures");
            Console.WriteLine("5. Déplacer une figure");
            Console.WriteLine("6. Quitter");
            Console.Write("\nVotre choix: ");

            string? choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    CreerCarre();
                    break;
                case "2":
                    CreerRectangle();
                    break;
                case "3":
                    CreerTriangle();
                    break;
                case "4":
                    AfficherFigures();
                    break;
                case "5":
                    DeplacerFigure();
                    break;
                case "6":
                    continuer = false;
                    Console.WriteLine("\nAu revoir!");
                    break;
                default:
                    Console.WriteLine("\nChoix invalide!");
                    Console.WriteLine("Appuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void CreerCarre()
    {
        Console.Clear();
        Console.WriteLine("=== Création d'un Carré ===\n");

        Point origine = SaisirPoint();
        double cote = SaisirDouble("Entrez le côté du carré: ");

        Carre carre = new Carre(origine, cote);
        _figureService.AjouterFigure(carre);

        Console.WriteLine($"\n{carre}");
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    private void CreerRectangle()
    {
        Console.Clear();
        Console.WriteLine("=== Création d'un Rectangle ===\n");

        Point origine = SaisirPoint();
        double longueur = SaisirDouble("Entrez la longueur du rectangle: ");
        double largeur = SaisirDouble("Entrez la largeur du rectangle: ");

        Rectangle rectangle = new Rectangle(origine, longueur, largeur);
        _figureService.AjouterFigure(rectangle);

        Console.WriteLine($"\n{rectangle}");
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    private void CreerTriangle()
    {
        Console.Clear();
        Console.WriteLine("=== Création d'un Triangle Isocèle ===\n");

        Point origine = SaisirPoint();
        double baseTriangle = SaisirDouble("Entrez la base du triangle: ");
        double hauteur = SaisirDouble("Entrez la hauteur du triangle: ");

        Triangle triangle = new Triangle(origine, baseTriangle, hauteur);
        _figureService.AjouterFigure(triangle);

        Console.WriteLine($"\n{triangle}");
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    private void AfficherFigures()
    {
        Console.Clear();
        _figureService.AfficherToutesFigures();
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    private void DeplacerFigure()
    {
        Console.Clear();
        Console.WriteLine("=== Déplacer une figure ===\n");

        _figureService.AfficherToutesFigures();

        if (_figureService.ObtenirToutesFigures().Count == 0)
        {
            Console.WriteLine("\nAppuyez sur une touche pour continuer...");
            Console.ReadKey();
            return;
        }

        Console.Write("\nNuméro de la figure à déplacer: ");
        if (int.TryParse(Console.ReadLine(), out int numero))
        {
            double deltaX = SaisirDouble("Déplacement en X: ");
            double deltaY = SaisirDouble("Déplacement en Y: ");

            _figureService.DeplacerFigure(numero - 1, deltaX, deltaY);
        }
        else
        {
            Console.WriteLine("\nNuméro invalide!");
        }

        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    private Point SaisirPoint()
    {
        Console.WriteLine("--- Point d'origine ---");
        double x = SaisirDouble("Entrez la coordonnée X: ");
        double y = SaisirDouble("Entrez la coordonnée Y: ");
        return new Point(x, y);
    }

    private double SaisirDouble(string message)
    {
        double valeur;
        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), out valeur) && valeur > 0)
            {
                return valeur;
            }
            Console.WriteLine("Valeur invalide! Veuillez entrer un nombre positif.");
        }
    }
}

