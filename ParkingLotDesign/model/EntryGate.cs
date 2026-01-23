using ParkingLotDesign.enums;
using ParkingLotDesign.service;

namespace ParkingLotDesign.model;

public class EntryGate : Gate
{
    public EntryGate(string id) : base(id)
    {
    }

    public override GateType gateType()
    {
        return GateType.ENTRY;
    }
    
    public Ticket? ParkVehicle(Vehicle vehicle, DateTime entryTime)
    {
        var parkingLot = ParkingLot.Instance;
        return parkingLot.ParkVehicle(vehicle, entryTime);
    }
}