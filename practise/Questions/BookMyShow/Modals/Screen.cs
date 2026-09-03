using System;
using BookMyShow.Modals.Seat;

namespace BookMyShow.Modals.Screen;

public class Screen {
    public Guid Id {get;}
    public String Name {get;}
    public List<Seat> Seats {get;}

    public Screen(string name,List<Seat> _seats) {
        Id = Guid.NewGuid();
        Name = name;
        Seats = _seats;
    }
}