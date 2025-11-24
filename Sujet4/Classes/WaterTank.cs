namespace Sujet4.Classes;

public class WaterTank
{
    private double _capacity;
    private double _currentVolume;
    private double _emptyWeight;
    private static double _totalWaterVolume;
    
    public WaterTank(double capacity, double emptyWeight)
    {
        _capacity = capacity;
        _emptyWeight = emptyWeight;
        _currentVolume = 0;
        _totalWaterVolume += _currentVolume;
        
    }
    
    public void Fill(double volume)
    {
        if (volume < 0)
            throw new ArgumentException("Le volume ne peut pas être négatif.");

        double availableSpace = _capacity - _currentVolume;
        double added = Math.Min(volume, availableSpace);

        _currentVolume += added;
        _totalWaterVolume += added;

        if (volume > availableSpace)
        {
            Console.WriteLine("Le réservoir est plein. Le volume excédentaire a été perdu.");
        }
    }
    
    public void Drain(double volume)
    {
        if (volume < 0) throw new ArgumentException("Le volume ne peut pas être négatif.");

        double removed = Math.Min(volume, _currentVolume);

        _currentVolume -= removed;
        _totalWaterVolume -= removed;
        
        if (volume > removed)
        {
            Console.WriteLine("Le réservoir est vide. Le volume demandé n'a pas pu être retiré.");
        }
    }    
    public double GetCurrentVolume()
    {
        return _currentVolume;
    }
    
    public double GetTotalWeight()
    {
        return _currentVolume + _emptyWeight;
    }
    
    public static double GetTotalWaterVolume()
    {
        return _totalWaterVolume;
    }
}