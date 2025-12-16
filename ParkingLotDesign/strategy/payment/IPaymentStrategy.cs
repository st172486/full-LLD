using ParkingLotDesign.model;

namespace ParkingLotDesign.strategy.payment;

    public interface IPaymentStrategy
    {
        Boolean ProcessPayment(Ticket ticket,double amount);
    }
