using System;
namespace CarRentalDesign.product;

public class Vehicle
{
   public int vehicleId { get; }
   public string vehicleNumber { get; }  
   public VehicleType vehicleType { get; }
   public VehicleStatus vehicleStatus { get; }
   public decimal pricePerDay { get; }

   public Vehicle(int vehicleId, string vehicleNumber, VehicleType vehicleType, VehicleStatus vehicleStatus, decimal pricePerDay)
   {
      this.vehicleId = vehicleId;
      this.vehicleNumber = vehicleNumber;
      this.vehicleType = vehicleType;
      this.vehicleStatus = vehicleStatus;
      this.pricePerDay = pricePerDay;
   } 
}