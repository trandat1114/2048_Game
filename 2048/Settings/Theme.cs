using _2048.UI.Border;

namespace _2048.Settings;

public sealed record Theme(
    string       Name,
    BorderStyle  Border,
    ConsoleColor Primary,
    ConsoleColor Accent
);

public static class Themes
{
    public static readonly Theme Classic = new(
        "Classic", BorderStyle.Double,
        Primary: ConsoleColor.Cyan,
        Accent:  ConsoleColor.Yellow);

    public static readonly Theme Matrix = new(
        "Matrix", BorderStyle.Single,
        Primary: ConsoleColor.Green,
        Accent:  ConsoleColor.DarkGreen);

    public static readonly Theme Retro = new(
        "Retro", BorderStyle.ASCII,
        Primary: ConsoleColor.White,
        Accent:  ConsoleColor.Gray);

    public static readonly Theme Neon = new(
        "Neon", BorderStyle.Rounded,
        Primary: ConsoleColor.Magenta,
        Accent:  ConsoleColor.Cyan);

    public static readonly Theme[] All = [Classic, Matrix, Retro, Neon];
}
