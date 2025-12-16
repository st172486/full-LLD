using System;
using System.Collections.Generic;
using ParkingLotDesign.enums;
namespace ParkingLotDesign.strategy.pricing;

public class EventBasedPricing : IPricingStrategy
{
    // Event pricing: Higher per-hour rates
    private static readonly Dictionary<VehicleType, double> EventHourlyRates =
        new Dictionary<VehicleType, double>
        {
            { VehicleType.Car, 50.0 },
            { VehicleType.Bike, 30.0 },
            { VehicleType.Truck, 70.0 }
        };

    public double calculateFee(
        VehicleType type,
        DateTime entryTime,
        DateTime exitTime)
    {
        var durationMinutes = (exitTime - entryTime).TotalMinutes;

        // Always round up to the next hour
        var hours = (long)Math.Ceiling(durationMinutes / 60.0);

        EventHourlyRates.TryGetValue(type, out var ratePerHour);

        return ratePerHour * hours;
    }
}
