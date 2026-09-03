using System;

namespace BookMyShow.Modals.ShowSeat;

public class ShowSeat {
     public Guid Id {get;}
     public Seat Seat {get;}
     public Show Show {get;}
     public decimal Price {get;}
     public SeatStatus SeatStatus {get;}


     public ShowSeat(Show show,Seat seat,decimal price)
    {
        Id = Guid.NewGuid();
        Show = show;
        Seat = seat;
        Price = price;
        Status = SeatStatus.Available;
    }

    public void MarkBooked() {
        Status = SeatStatus.Booked;
    }
    public void  MarkAvailable(){
        Status = SeatStatus.Available;
    }
}