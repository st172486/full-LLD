using ParkingLotDesign.enums;

namespace ParkingLotDesign.strategy.pricing
{
    public interface IPricingStrategy
    {
            double calculateFee(VehicleType type, DateTime entryTime,DateTime exitTime);
    }
}