using ParkingLotDesign.enums;
using ParkingLotDesign.model;
using ParkingLotDesign.strategy.payment;

namespace ParkingLotDesign.service;

public class PaymentProcessor
{
    private readonly IPaymentStrategy _paymentStrategy;

    public PaymentProcessor(IPaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }

    public Boolean Pay(Ticket ticket, Double amount)
    {
        Boolean success = _paymentStrategy.ProcessPayment(ticket, amount);
        if (success)
        {
           ticket.PaymentStatus = PaymentStatus.SUCCESS;
        }
        else
        {
            ticket.PaymentStatus = PaymentStatus.FAILED;
        }
        return success;
    }
}