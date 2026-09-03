using System;
using BookMyShow.Modals.Screen;

namespace BookMyShow.Modals.Theater;

public class Theater {
    public Guid Id {get;}
    public string Name {get;}
    public List<Screen> Screens {get;}

    public Theater(string _name,List<Screen> _screens){
        Id = Guid.NewGuid();
        Name = _name;
        Screens = _screens;
    }
}