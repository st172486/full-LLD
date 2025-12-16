using System;
using ParkingLotDesign.enums;
namespace ParkingLotDesign.strategy.pricing;

public class TimeBasedPricing : IPricingStrategy
{
    // Peak period hours (e.g., 08:00 to 17:00)
    private static readonly TimeSpan PeakStart = new TimeSpan(8, 0, 0);
    private static readonly TimeSpan PeakEnd   = new TimeSpan(17, 0, 0);

    private bool IsPeak(TimeSpan time)
    {
        return time >= PeakStart && time <= PeakEnd;
    }

    public double calculateFee(
        VehicleType type,
        DateTime entryTime,
        DateTime exitTime)
    {
        if (exitTime < entryTime)
            throw new ArgumentException("Exit time before entry time");

        var durationMinutes = (exitTime - entryTime).TotalMinutes;
        var totalHours = (long)Math.Ceiling(durationMinutes / 60.0);

        int peakHours = 0;
        int nonPeakHours = 0;

        // Truncate entry time to the start of the hour
        var cursor = new DateTime(
            entryTime.Year,
            entryTime.Month,
            entryTime.Day,
            entryTime.Hour,
            0,
            0);

        for (int i = 0; i < totalHours; i++)
        {
            var hourStart = cursor.TimeOfDay;

            if (IsPeak(hourStart))
                peakHours++;
            else
                nonPeakHours++;

            cursor = cursor.AddHours(1);
        }

        double peakRate = type switch
        {
            VehicleType.Car => 30.0,
            VehicleType.Bike => 15.0,
            VehicleType.Truck => 50.0,
            _ => 0.0
        };

        double nonPeakRate = type switch
        {
            VehicleType.Car => 20.0,
            VehicleType.Bike => 10.0,
            VehicleType.Truck => 30.0,
            _ => 0.0
        };

        return peakHours * peakRate + nonPeakHours * nonPeakRate;
    }
}
