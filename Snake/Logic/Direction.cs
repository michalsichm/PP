namespace Snake.Logic;

public enum Direction { Up, Down, Left, Right }

public static class DirectionExtensions
{
    public static bool IsOppositeTo(this Direction a, Direction b) =>
        (a, b) is (Direction.Up, Direction.Down)
              or (Direction.Down, Direction.Up)
              or (Direction.Left, Direction.Right)
              or (Direction.Right, Direction.Left);
}
