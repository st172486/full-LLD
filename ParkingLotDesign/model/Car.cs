namespace ParkingLotDesign.model;

public class Car : Vehicle
{
    public Car(string number) : base(number, enums.VehicleType.Car)
    {
    }
}