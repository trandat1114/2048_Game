namespace _2048.Rendering;

public static class ColorTheme
{
    public static ConsoleColor GetColor(int value) => value switch
    {
        0 => ConsoleColor.DarkGray,
        2 => ConsoleColor.White,
        4 => ConsoleColor.Gray,
        8 => ConsoleColor.Yellow,
        16 => ConsoleColor.DarkYellow,
        32 => ConsoleColor.Red,
        64 => ConsoleColor.DarkRed,
        128 => ConsoleColor.Green,
        256 => ConsoleColor.DarkGreen,
        512 => ConsoleColor.Cyan,
        1024 => ConsoleColor.DarkCyan,
        2048 => ConsoleColor.Magenta,
        _ => ConsoleColor.DarkMagenta
    };
}
