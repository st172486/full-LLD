namespace TicTacToe.modal;

public class Board
{
    public int Size { get; private set; }
    public PlayingPiece[][] BoardGrid { get; private set; }

    public Board(int size)
    {
        Size = size;
        BoardGrid = new PlayingPiece[size][];
        for (int i = 0; i < size; i++)
        {
            BoardGrid[i] = new PlayingPiece[size];
        }
    }
}