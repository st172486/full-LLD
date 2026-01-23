namespace ParkingLotDesign.model;
using ParkingLotDesign.enums;
public abstract class Vehicle
{
    private readonly string number;
    private readonly VehicleType type;
    
    public VehicleType Type => type;
    
    public Vehicle(string number, VehicleType type)
    {
        this.number = number;
        this.type = type;
    }
}