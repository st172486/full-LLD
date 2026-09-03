using System;

namespace BookMyShow.Modals.BookingSeat;

public class BookingSeat {
    public Guid Id {get;}
    public Seat Seat {get;}
    public decimal Price {get;}

    public BookingSeat(
        Seat seat,
        decimal price)
    {
        Id = Guid.NewGuid();
        Seat = seat;
        Price = price;
    }
}