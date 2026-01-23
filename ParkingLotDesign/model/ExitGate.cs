using ParkingLotDesign.enums;
using ParkingLotDesign.service;

namespace ParkingLotDesign.model;

public class ExitGate : Gate
{
    public ExitGate(string id) : base(id)
    {
    }

    public override GateType gateType()
    {
        return GateType.EXIT;
    }
    
    public void UnparkVehicle(string ticketId, DateTime exitTime, PaymentMode paymentMode)
    {
        var parkingLot = ParkingLot.Instance;
        parkingLot.UnparkVehicle(ticketId, exitTime, paymentMode);
    }
}
