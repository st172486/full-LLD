using System.Collections.Generic;
using ParkingLotDesign.enums;
namespace ParkingLotDesign.model;
public class ParkingFloor
{
    public string Id { get; }

    // SpotId -> ParkingSpot
    private readonly Dictionary<string, ParkingSpot> _spots =
        new Dictionary<string, ParkingSpot>();
    
    public Dictionary<string, ParkingSpot> Spots => _spots;

    public ParkingFloor(string id)
    {
        Id = id;
    }

    public void AddSpot(ParkingSpot spot)
    {
        _spots[spot.Id] = spot;
    }

    public ParkingSpot? FindAvailableSpot(VehicleType vehicleType)
    {
        foreach (var spot in _spots.Values)
        {
            if (spot.AllowedType == vehicleType && spot.TryOccupy())
            {
                return spot;
            }
        }
        return null;
    }

    public void PrintStatus()
    {
        Console.WriteLine($"Floor: {Id}");
        
        foreach (var spot in _spots.Values)
        {
            string status = spot.IsOccupied() ? "Occupied" : "Free";
            Console.WriteLine($" Spot {spot.Id} [{spot.AllowedType}] - {status}");
        }
    }
}
