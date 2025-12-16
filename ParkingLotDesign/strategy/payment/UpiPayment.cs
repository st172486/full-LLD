using ParkingLotDesign.model;

namespace ParkingLotDesign.strategy.payment;

public class UpiPayment : IPaymentStrategy
{
    public Boolean ProcessPayment(Ticket ticket, double amount)
    {
        Console.WriteLine("Paid ₹" + amount + " for ticket " + ticket.TicketId + " via UPI.");
        return true;
    }
}