using TicTacToe.modal;
using TicTacToe.services;

// Create playing pieces
PlayingPiece pieceX = new PlayingPieceX();
PlayingPiece pieceO = new PlayingPieceO();

// Create two players
Player player1 = new Player("Player 1", pieceX);
Player player2 = new Player("Player 2", pieceO);

// Create a queue and add players
Queue<Player> players = new Queue<Player>();
players.Enqueue(player1);
players.Enqueue(player2);

// Create a 3x3 board
Board board = new Board(3);

// Create game instance
Game game = new Game(players, board);

// Start the game
Console.WriteLine("Welcome to Tic-Tac-Toe!");
Console.WriteLine("========================\n");

string result = game.StartGame();

Console.WriteLine("\n========================");
Console.WriteLine(result);
Console.WriteLine("========================");
