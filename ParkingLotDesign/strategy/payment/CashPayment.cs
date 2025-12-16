using ParkingLotDesign.model;

namespace ParkingLotDesign.strategy.payment;

public class CashPayment : IPaymentStrategy
{
    public Boolean ProcessPayment(Ticket ticket, double amount)
    {
        Console.WriteLine("Paid ₹" + amount + " for ticket " + ticket.TicketId + " via Cash.");
        return true;
    }
}