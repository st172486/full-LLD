using System;
using BookMyShow.Modals.User;
using BookMyShow.Modals.BookingSeat;
using BookMyShow.Modals.Show;

namespace BookMyShow.Modals.Booking;

public class Booking {
    public Guid Id {get;}
    public User User {get;}
    public List<BookingSeat> BookingSeats {get;}
    public Show Show {get;}
    public decimal TotalAmount {get;}
    public BookingStatus BookingStatus {get;}
    public List<Seat> Seats {get;}

     public Booking(
        User user,
        Show show,
        IEnumerable<BookingSeat> _bookingSeats,
        Seat _seats)
    {
        Id = Guid.NewGuid();

        User = user;
        Show = show;
        BookingSeats = _bookingSeats;
        TotalAmount = _bookingSeats.Sum(x => x.Price);
        BookingStatus = BookingStatus.Pending;
        Seats = _seats;

    }

     public void Confirm()
    {
        if (Status != BookingStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending booking can be confirmed.");
        }

        Status = BookingStatus.Confirmed;
    }

    public void Fail()
    {
        if (Status != BookingStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending booking can fail.");
        }

        Status = BookingStatus.Failed;
    }

    public void Cancel()
    {
        if (Status != BookingStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "Only confirmed booking can be cancelled.");
        }

        Status = BookingStatus.Cancelled;
    }
}