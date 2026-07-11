using _2048.Enum;

namespace _2048.Game;

public readonly struct MoveResult
{
    public bool Moved { get; init; }
    public int ScoreGained { get; init; }
}

public static class MoveEngine
{
    public static MoveResult Move(Board board, Direction direction)
    {
        bool moved = false;
        int scoreGained = 0;

        for (int i = 0; i < Board.Size; i++)
        {
            int[] line = ExtractLine(board, direction, i);
            var (newLine, gained, lineMoved) = SlideLine(line);

            moved |= lineMoved;
            scoreGained += gained;
            WriteLine(board, direction, i, newLine);
        }

        return new MoveResult { Moved = moved, ScoreGained = scoreGained };
    }

    private static (int[] line, int gained, bool moved) SlideLine(int[] line)
    {
        int[] compressed = Compress(line);
        int gained = 0;

        for (int i = 0; i < compressed.Length - 1; i++)
        {
            if (compressed[i] != 0 && compressed[i] == compressed[i + 1])
            {
                compressed[i] *= 2;
                gained += compressed[i];
                compressed[i + 1] = 0;
            }
        }

        int[] result = Compress(compressed);
        bool moved = !result.SequenceEqual(line);
        return (result, gained, moved);
    }

    private static int[] Compress(int[] line)
    {
        var values = line.Where(v => v != 0).ToArray();
        var result = new int[line.Length];
        Array.Copy(values, result, values.Length);
        return result;
    }

    private static int[] ExtractLine(Board board, Direction direction, int index)
    {
        var line = new int[Board.Size];

        for (int j = 0; j < Board.Size; j++)
        {
            line[j] = direction switch
            {
                Direction.Left => board.Grid[index, j].Value,
                Direction.Right => board.Grid[index, Board.Size - 1 - j].Value,
                Direction.Up => board.Grid[j, index].Value,
                Direction.Down => board.Grid[Board.Size - 1 - j, index].Value,
                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };
        }

        return line;
    }

    private static void WriteLine(Board board, Direction direction, int index, int[] line)
    {
        for (int j = 0; j < Board.Size; j++)
        {
            var tile = new Tile(line[j]);

            switch (direction)
            {
                case Direction.Left:
                    board.Grid[index, j] = tile;
                    break;
                case Direction.Right:
                    board.Grid[index, Board.Size - 1 - j] = tile;
                    break;
                case Direction.Up:
                    board.Grid[j, index] = tile;
                    break;
                case Direction.Down:
                    board.Grid[Board.Size - 1 - j, index] = tile;
                    break;
            }
        }
    }
}
