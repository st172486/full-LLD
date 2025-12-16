namespace ParkingLotDesign.model;

public class Truck : Vehicle
{
    public Truck(string number) : base(number, enums.VehicleType.Truck)
    {
    }
}