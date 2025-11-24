namespace Sujet1.Classes;

public class Chaise
{
    private int _numberOfLegs;
    private string _material;
    private string _color;
    
    public Chaise()
    {
        _color = "Marron";
        _numberOfLegs = 4;
        _material = "Bois";
    }
    
    public Chaise(int numberOfLegs, string color, string material)
    {
        _color = color;
        _numberOfLegs = numberOfLegs;
        _material = material;
    }
    
    public int NumberOfLegs
    {
        get => _numberOfLegs;
        set => _numberOfLegs = value;
    }
    
    public string Material
    {
        get => _material;
        set => _material = value;
    }
    
    public string Color
    {
        get => _color;
        set => _color = value;
    }
    
    public override string ToString()
    {
        return $"Je suis une {nameof(Chaise)}, avec {_numberOfLegs} pieds, en {_material} et de couleur {_color}.";
    }
}