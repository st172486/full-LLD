using Microsoft.VisualBasic;
using ParkingLotDesign.enums;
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
    
    public Ticket ParkVehicle(Vehicle vehicle, DateAndTime entryTime)
    {
        
    }
}