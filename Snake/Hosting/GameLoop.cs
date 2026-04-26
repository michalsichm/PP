using System.Diagnostics;
using Snake.Input;
using Snake.Logic;
using Snake.Rendering;

namespace Snake.Hosting;

public sealed class GameLoop(
    SnakeGame game,
    IInputSource input,
    IGameRenderer renderer,
    TimeSpan tickInterval)
{
    private readonly SnakeGame _game = game;
    private readonly IInputSource _input = input;
    private readonly IGameRenderer _renderer = renderer;
    private readonly TimeSpan _tickInterval = tickInterval;

    public void Run(Board board)
    {
        _renderer.Initialize(board);
        _renderer.DrawFrame(_game.Snapshot());

        while (!_game.IsGameOver)
        {
            var direction = WaitForTickAndReadInput();
            _game.Tick(direction);
            _renderer.DrawFrame(_game.Snapshot());
        }

        _renderer.DrawGameOver(_game.Score);
    }

    private Direction? WaitForTickAndReadInput()
    {
        Direction? chosen = null;
        var stopwatch = Stopwatch.StartNew();

        while (stopwatch.Elapsed < _tickInterval)
        {
            chosen ??= _input.TryReadDirection();
            Thread.Sleep(100);
        }

        return chosen;
    }
}
