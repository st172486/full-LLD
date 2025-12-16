using TravelStrategies;


public class Program
{
    public static void Main(string[] args)
    {
        var carTravel = new CabTravel();
        var bikeTravel = new TrainTravel();
        var walkTravel = new BusTravel();

        var travelByCar = new TravelContext(carTravel);
        travelByCar.Travel();

        var travelByBike = new TravelContext(bikeTravel);
        travelByBike.Travel();

        var travelByWalk = new TravelContext(walkTravel);
        travelByWalk.Travel();
    }
}


