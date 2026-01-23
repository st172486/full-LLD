using TicTacToe.enums;

namespace TicTacToe.modal;

public abstract class PlayingPiece
{
    public PieceType Type { get; private set; }

    public PlayingPiece(PieceType type)
    {
        Type = type;
    }
}