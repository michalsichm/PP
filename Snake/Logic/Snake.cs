namespace Snake.Logic;

public sealed class Snake
{
    private readonly LinkedList<Position> _segments = new();

    public Direction CurrentDirection { get; private set; }
    public Position Head => _segments.First!.Value;
    public IEnumerable<Position> Body => _segments.Skip(1);
    public int Length => _segments.Count;

    public Snake(Position start, Direction initialDirection)
    {
        _segments.AddFirst(start);
        CurrentDirection = initialDirection;
    }

    public void Advance(Direction nextDirection, bool grow)
    {
        CurrentDirection = nextDirection;
        _segments.AddFirst(Head.Step(nextDirection));
        if (!grow) _segments.RemoveLast();
    }

    public bool BodyContains(Position p) => Body.Contains(p);
}
