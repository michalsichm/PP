using Snake.Logic;

namespace Snake.Input;

public interface IInputSource
{
    Direction? TryReadDirection();
}
