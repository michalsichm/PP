using Snake.Logic;

namespace Snake.Rendering;

public interface IGameRenderer
{
    void Initialize(Board board);
    void DrawFrame(GameSnapshot snapshot);
    void DrawGameOver(int score);
}
