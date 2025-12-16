
using ParkingLotDesign.enums;
namespace ParkingLotDesign.model;
public class ParkingSpot
{
    public string Id { get; }
    public VehicleType AllowedType { get; }

    private bool _occupied;

    public ParkingSpot(string id, VehicleType allowedType)
    {
        Id = id;
        AllowedType = allowedType;
        _occupied = false;
    }

    public bool TryOccupy()
    {
        if (_occupied)
            return false;

        _occupied = true;
        return true;
    }

    public void Vacate()
    {
        _occupied = false;
    }

    public bool IsOccupied()
    {
        return _occupied;
    }
}
