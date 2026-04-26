using Snake.Logic;

namespace Snake.Input;

public sealed class ConsoleInputSource : IInputSource
{
    public Direction? TryReadDirection()
    {
        if (!Console.KeyAvailable) return null;

        return Console.ReadKey(intercept: true).Key switch
        {
            ConsoleKey.UpArrow => Direction.Up,
            ConsoleKey.DownArrow => Direction.Down,
            ConsoleKey.LeftArrow => Direction.Left,
            ConsoleKey.RightArrow => Direction.Right,
            _ => null
        };
    }
}
