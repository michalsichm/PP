namespace Snake.Logic;

public sealed class SnakeGame
{
    private readonly Board _board;
    private readonly Snake _snake;
    private readonly Random _rng = new();
    private Position _berry;

    public int Score { get; private set; }
    public bool IsGameOver { get; private set; }

    public SnakeGame(Board board)
    {
        _board = board;
        _snake = new Snake(board.Center, Direction.Right);
        _berry = SpawnBerryAwayFromSnake();
    }

    public void Tick(Direction? requestedDirection)
    {
        if (IsGameOver) return;

        var nextDirection = ChooseNextDirection(requestedDirection);
        var nextHead = _snake.Head.Step(nextDirection);

        if (!_board.IsInsideWalls(nextHead) || _snake.BodyContains(nextHead))
        {
            IsGameOver = true;
            return;
        }

        var eating = nextHead == _berry;
        _snake.Advance(nextDirection, grow: eating);

        if (eating)
        {
            Score++;
            _berry = SpawnBerryAwayFromSnake();
        }
    }

    public GameSnapshot Snapshot() => new(
        _board.Width, _board.Height,
        _snake.Head, _snake.Body.ToList(),
        _berry, Score, IsGameOver);

    private Direction ChooseNextDirection(Direction? requested) =>
        requested is Direction d && !d.IsOppositeTo(_snake.CurrentDirection)
            ? d
            : _snake.CurrentDirection;

    private Position SpawnBerryAwayFromSnake()
    {
        Position candidate;
        do
        {
            candidate = new Position(
                _rng.Next(1, _board.Width - 1),
                _rng.Next(1, _board.Height - 2));
        }
        while (candidate == _snake.Head || _snake.BodyContains(candidate));
        return candidate;
    }
}
