using TicTacToe.modal;

namespace TicTacToe.services;

public class Game
{
    public Queue<Player> Players { get; private set; }
    public Board GameBoard { get; private set; }

    public Game(Queue<Player> players, Board board)
    {
        Players = players;
        GameBoard = board;
    }

    public string StartGame()
    {
        bool noWinner = true;

        while (noWinner)
        {
            // Check if board is full
            if (!IsFreeCellAvailable())
            {
                return "Game Tied!";
            }

            // Get current player's turn
            Player currentPlayer = Players.Dequeue();

            // Display the board
            PrintBoard();

            // Get input from user for cell position
            Console.WriteLine($"{currentPlayer.Name}'s turn (Playing {currentPlayer.PlayingPiece.Type})");
            Console.Write("Enter row (0-indexed): ");
            int row = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Enter column (0-indexed): ");
            int col = int.Parse(Console.ReadLine() ?? "0");

            // Validate the move
            if (row < 0 || row >= GameBoard.Size || col < 0 || col >= GameBoard.Size)
            {
                Console.WriteLine("Invalid position! Try again.");
                Players.Enqueue(currentPlayer);
                continue;
            }

            if (GameBoard.BoardGrid[row][col] != null)
            {
                Console.WriteLine("Cell already occupied! Try again.");
                Players.Enqueue(currentPlayer);
                continue;
            }

            // Place the piece
            GameBoard.BoardGrid[row][col] = currentPlayer.PlayingPiece;

            // Check if current player won
            if (IsThereWinner(row, col, currentPlayer.PlayingPiece))
            {
                PrintBoard();
                return $"{currentPlayer.Name} wins!";
            }

            // Add player back to queue for next turn
            Players.Enqueue(currentPlayer);
        }

        return "Game ended!";
    }

    private bool IsFreeCellAvailable()
    {
        for (int i = 0; i < GameBoard.Size; i++)
        {
            for (int j = 0; j < GameBoard.Size; j++)
            {
                if (GameBoard.BoardGrid[i][j] == null)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void PrintBoard()
    {
        Console.WriteLine("\nCurrent Board:");
        for (int i = 0; i < GameBoard.Size; i++)
        {
            Console.Write("| ");
            for (int j = 0; j < GameBoard.Size; j++)
            {
                if (GameBoard.BoardGrid[i][j] != null)
                {
                    Console.Write(GameBoard.BoardGrid[i][j].Type + " | ");
                }
                else
                {
                    Console.Write("  | ");
                }
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    private bool IsThereWinner(int row, int col, PlayingPiece piece)
    {
        // Check row
        bool rowMatch = true;
        for (int j = 0; j < GameBoard.Size; j++)
        {
            if (GameBoard.BoardGrid[row][j] == null || GameBoard.BoardGrid[row][j].Type != piece.Type)
            {
                rowMatch = false;
                break;
            }
        }
        if (rowMatch) return true;

        // Check column
        bool colMatch = true;
        for (int i = 0; i < GameBoard.Size; i++)
        {
            if (GameBoard.BoardGrid[i][col] == null || GameBoard.BoardGrid[i][col].Type != piece.Type)
            {
                colMatch = false;
                break;
            }
        }
        if (colMatch) return true;

        // Check diagonal (top-left to bottom-right)
        bool diagonalMatch = true;
        if (row == col)
        {
            for (int i = 0; i < GameBoard.Size; i++)
            {
                if (GameBoard.BoardGrid[i][i] == null || GameBoard.BoardGrid[i][i].Type != piece.Type)
                {
                    diagonalMatch = false;
                    break;
                }
            }
            if (diagonalMatch) return true;
        }

        // Check anti-diagonal (top-right to bottom-left)
        bool antiDiagonalMatch = true;
        if (row + col == GameBoard.Size - 1)
        {
            for (int i = 0; i < GameBoard.Size; i++)
            {
                if (GameBoard.BoardGrid[i][GameBoard.Size - 1 - i] == null || 
                    GameBoard.BoardGrid[i][GameBoard.Size - 1 - i].Type != piece.Type)
                {
                    antiDiagonalMatch = false;
                    break;
                }
            }
            if (antiDiagonalMatch) return true;
        }

        return false;
    }
}