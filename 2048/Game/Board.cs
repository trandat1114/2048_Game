namespace _2048.Game;

public class Board
{
    public const int Size = 4;
    public const int WinValue = 2048;

    public Tile[,] Grid { get; }

    private readonly Random _random = new();

    public Board()
    {
        Grid = new Tile[Size, Size];
    }

    public void Reset()
    {
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                Grid[y, x] = new Tile();

        SpawnTile();
        SpawnTile();
    }

    public (int y, int x)? SpawnTile()
    {
        var emptyCells = new List<(int y, int x)>();
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                if (Grid[y, x].IsEmpty)
                    emptyCells.Add((y, x));

        if (emptyCells.Count == 0)
            return null;

        var (ry, rx) = emptyCells[_random.Next(emptyCells.Count)];
        Grid[ry, rx] = new Tile(_random.NextDouble() < 0.9 ? 2 : 4);
        return (ry, rx);
    }

    public bool HasEmptyCell()
    {
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                if (Grid[y, x].IsEmpty)
                    return true;

        return false;
    }

    public bool HasWon()
    {
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                if (Grid[y, x].Value >= WinValue)
                    return true;

        return false;
    }

    public bool CanMove()
    {
        if (HasEmptyCell())
            return true;

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                int value = Grid[y, x].Value;

                if (x < Size - 1 && Grid[y, x + 1].Value == value)
                    return true;
                if (y < Size - 1 && Grid[y + 1, x].Value == value)
                    return true;
            }
        }

        return false;
    }

    public int[] ToFlatArray()
    {
        var flat = new int[Size * Size];
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                flat[y * Size + x] = Grid[y, x].Value;

        return flat;
    }

    public void LoadFromFlatArray(int[] flat)
    {
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                Grid[y, x] = new Tile(flat[y * Size + x]);
    }
}
