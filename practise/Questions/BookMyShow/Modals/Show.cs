using System;
using BookMyShow.Modals.Screen;
using BookMyShow.Modals.Movie;
using BookMyShow.Modals.ShowSeat;

namespace BookMyShow.Modals.Show;

public class Show {
    public int Id {get;}
    public Movie Movie {get;}
    public Screen Screen {get;}
    public DateTime StartTime {get;}
    public DateTime EndTime {get;}

    public List<ShowSeat> ShowSeat {get;}

    public Show(Movie _movie, Screen _screen,DateTime _startTime,DateTime _endTime,List<ShowSeat> _showSeat){
          Id = Guid.NewGuid();
          Movie = _movie;
          Screen = _screen;
          StartTime = _startTime;
          EndTime = _endTime;
          ShowSeat = _showSeat;
    }
}