namespace Snake.Logic;

public sealed record GameSnapshot(
    int BoardWidth,
    int BoardHeight,
    Position Head,
    IReadOnlyList<Position> Body,
    Position Berry,
    int Score,
    bool IsGameOver);
