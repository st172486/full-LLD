namespace TicTacToe.modal;

public class Player
{
    public string Name {get;private set;}
    public PlayingPiece PlayingPiece {get;private set;}

    public Player(string name, PlayingPiece playingPiece)
    {
        Name = name;
        PlayingPiece = playingPiece;
    }
}