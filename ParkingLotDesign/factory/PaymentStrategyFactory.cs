using System;
using ParkingLotDesign.enums;
using ParkingLotDesign.strategy.payment;

namespace ParkingLotDesign.factory.PaymentStrategyFactory;

public class PaymentStrategyFactory
{
    public static IPaymentStrategy get(PaymentMode paymentMode)
    {
        switch (paymentMode)
        {
            case PaymentMode.Cash:
                return new CashPayment();
            case PaymentMode.Card:
                return new CardPayment();
            case PaymentMode.UPI:
                return new UpiPayment();
            default:
                throw new ArgumentException("Invalid Payment Mode");
        }
    }
}
