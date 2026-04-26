namespace Snake.Logic;

public sealed class Board(int width, int height)
{
    public int Width { get; } = width;
    public int Height { get; } = height;

    public Position Center => new(Width / 2, Height / 2);

    public bool IsInsideWalls(Position p) =>
        p.X > 0 && p.X < Width - 1 && p.Y > 0 && p.Y < Height - 1;
}
