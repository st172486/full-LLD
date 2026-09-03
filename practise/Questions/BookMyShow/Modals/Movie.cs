using System;

namespace BookMyShow.Modals.Movie;

public class Movie {
    public Guid Id {get;}
    public string Title {get;}

    public Movie(string _title){
        Id = Guid.NewGuid();
        Title = _title;
    }
}