using System;
using ParkingLotDesign.enums;
using ParkingLotDesign.model;

namespace ParkingLotDesign.factory.VehicleFactory;

public class VehicleFactory
{
    public static Vehicle get(VehicleType vehicleType,string number)
    {
        return vehicleType switch
        {
            VehicleType.Car => new Car(number),
            VehicleType.Bike => new Bike(number),
            VehicleType.Truck => new Truck(number),
            _ => throw new ArgumentOutOfRangeException(nameof(vehicleType), "Invalid vehicle type")
        };
    }
}