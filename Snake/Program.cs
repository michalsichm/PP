using Snake.Hosting;
using Snake.Input;
using Snake.Logic;
using Snake.Rendering;

const int boardWidth = 32;
const int boardHeight = 16;
var tickInterval = TimeSpan.FromMilliseconds(500);

var board = new Board(boardWidth, boardHeight);
var game = new SnakeGame(board);
var loop = new GameLoop(game, new ConsoleInputSource(), new ConsoleRenderer(), tickInterval);


loop.Run(board);
