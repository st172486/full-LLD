using ParkingLotDesign.enums;

namespace ParkingLotDesign.model;

public abstract class Gate
{
    private readonly string Id;

    public Gate(string id)
    {
        Id = id;
    }
    public abstract GateType gateType();
}