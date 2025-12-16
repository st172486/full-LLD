using System;
using ParkingLotDesign.enums;
using ParkingLotDesign.strategy.pricing;
namespace ParkingLotDesign.factory.PricingStrategyFactory;

public class PricingStrategyFactory
{
    public static IPricingStrategy get(PricingStrategyType pricingStrategyType)
    {
        switch (pricingStrategyType)
        {
            case PricingStrategyType.TIME_BASED:
                return new TimeBasedPricing();
            case PricingStrategyType.EVENT_BASED:
                return new EventBasedPricing();
            default:
                throw new ArgumentException("Invalid Pricing Strategy Type");
        }
    }
}

