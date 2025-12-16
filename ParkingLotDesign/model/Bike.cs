namespace ParkingLotDesign.model;

public class Bike : Vehicle
{
    public Bike(string number) : base(number, enums.VehicleType.Bike)
    {
    }
}