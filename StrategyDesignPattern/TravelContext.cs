using System.Diagnostics.Contracts;

namespace TravelStrategies;

public class TravelContext
{
    private readonly ITravelStrategy _travelStrategy;
    
    public TravelContext(ITravelStrategy travelStrategy)
    {
        _travelStrategy = travelStrategy;
    }

    public void Travel()
    {
        Console.WriteLine("Starting travel...");
        _travelStrategy.Travel();
    }

}