using Snake.Logic;

namespace Snake.Rendering;

public sealed class ConsoleRenderer : IGameRenderer
{
    private const char Block = '■';

    private GameSnapshot? _previous;

    public void Initialize(Board board)
    {
        Console.CursorVisible = false;
        Console.WindowHeight = board.Height;
        Console.WindowWidth = board.Width;
        Console.Clear();
        DrawWalls(board);
    }

    public void DrawFrame(GameSnapshot snapshot)
    {
        EraseDisappearedCells(snapshot);
        DrawCell(snapshot.Berry, ConsoleColor.Cyan);
        foreach (var segment in snapshot.Body) DrawCell(segment, ConsoleColor.Green);
        DrawCell(snapshot.Head, ConsoleColor.Red);
        _previous = snapshot;
    }

    public void DrawGameOver(int score)
    {
        Console.ResetColor();
        var message = $"Game over, Score: {score}";
        Console.SetCursorPosition(
            Math.Max(0, (Console.WindowWidth - message.Length + 1) / 2),
            Console.WindowHeight / 2);
        Console.WriteLine(message);
    }

    private static void DrawWalls(Board board)
    {
        for (int x = 0; x < board.Width; x++)
        {
            DrawCell(new Position(x, 0), ConsoleColor.White);
            DrawCell(new Position(x, board.Height - 1), ConsoleColor.White);
        }
        for (int y = 1; y < board.Height - 1; y++)
        {
            DrawCell(new Position(0, y), ConsoleColor.White);
            DrawCell(new Position(board.Width - 1, y), ConsoleColor.White);
        }
    }

    private void EraseDisappearedCells(GameSnapshot current)
    {
        if (_previous is null) return;

        var stillVisible = new HashSet<Position>(current.Body) { current.Head, current.Berry };

        foreach (var cell in _previous.Body.Append(_previous.Head).Append(_previous.Berry))
            if (!stillVisible.Contains(cell)) ClearCell(cell);
    }

    private static void DrawCell(Position p, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.SetCursorPosition(p.X, p.Y);
        Console.Write(Block);
    }

    private static void ClearCell(Position p)
    {
        Console.SetCursorPosition(p.X, p.Y);
        Console.Write(' ');
    }
}
