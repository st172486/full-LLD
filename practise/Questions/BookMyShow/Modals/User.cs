using System;

namespace BookMyShow.Modals.User;

public class User {
    public int _userId {get;}
    public String _name{get;}

    public User(string name, int userId){
        _name = name;
        _userId = userId;
    }
}