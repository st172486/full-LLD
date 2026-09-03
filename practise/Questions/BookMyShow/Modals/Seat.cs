using System;
using BookMyShow.Modals.Enum;

namespace BookMyShow.Modals.Seat;

public class Seat {
    public Guid Id {get;}
    public string Row {get;}
    public int Number {get;}
    public SeatType type {get;}


    public Seat(string _row,int _number,SeatType _type){
        Id = Guid.NewGuid();
        Row = _row;
        Number = _number;
        Type = _type;
    }
}