namespace _2048.Game;

public struct Tile
{
    public int Value { get; set; }

    public Tile(int value = 0)
    {
        Value = value;
    }

    public bool IsEmpty => Value == 0;
}
