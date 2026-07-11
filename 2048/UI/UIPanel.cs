using _2048.UI.Border;

namespace _2048.UI;

public class UIPanel
{
    public int Width { get; }
    public int InnerWidth => Width - 2;

    public BorderSet Borders { get; set; }
    public ConsoleColor BorderColor  { get; set; } = ConsoleColor.White;
    public ConsoleColor ContentColor { get; set; } = ConsoleColor.White;
    public ConsoleColor TitleColor   { get; set; } = ConsoleColor.Cyan;

    public UIPanel(int width, BorderStyle style = BorderStyle.Double)
    {
        Width   = width;
        Borders = BorderStyles.Get(style);
    }

    public string BuildTop()    => $"{Borders.TopLeft}{new string(Borders.Horiz, InnerWidth)}{Borders.TopRight}";
    public string BuildBottom() => $"{Borders.BotLeft}{new string(Borders.Horiz, InnerWidth)}{Borders.BotRight}";
    public string BuildSep()    => $"{Borders.TeeRight}{new string(Borders.Horiz, InnerWidth)}{Borders.TeeLeft}";

    public string BuildRow(string content)
    {
        string inner = content.Length > InnerWidth ? content[..InnerWidth] : content.PadRight(InnerWidth);
        return $"{Borders.Vert}{inner}{Borders.Vert}";
    }

    public string BuildTitleRow(string text)
        => BuildRow(text.PadLeft((InnerWidth + text.Length) / 2).PadRight(InnerWidth));

    public string BuildEmptyRow() => BuildRow(string.Empty);

    public void PrintTop(ConsoleColor? c = null)
    {
        Console.ForegroundColor = c ?? BorderColor;
        Console.WriteLine(BuildTop());
        Console.ResetColor();
    }

    public void PrintBottom(ConsoleColor? c = null)
    {
        Console.ForegroundColor = c ?? BorderColor;
        Console.WriteLine(BuildBottom());
        Console.ResetColor();
    }

    public void PrintSep(ConsoleColor? c = null)
    {
        Console.ForegroundColor = c ?? BorderColor;
        Console.WriteLine(BuildSep());
        Console.ResetColor();
    }

    public void PrintTitle(string text, ConsoleColor? fg = null, ConsoleColor? border = null)
    {
        string centered = text.PadLeft((InnerWidth + text.Length) / 2).PadRight(InnerWidth);
        PrintRow(centered, fg ?? TitleColor, border);
    }

    public void PrintRow(string content, ConsoleColor? fg = null, ConsoleColor? border = null)
    {
        var bc = border ?? BorderColor;
        string inner = content.Length > InnerWidth ? content[..InnerWidth] : content.PadRight(InnerWidth);
        Console.ForegroundColor = bc;
        Console.Write(Borders.Vert);
        Console.ForegroundColor = fg ?? ContentColor;
        Console.Write(inner);
        Console.ForegroundColor = bc;
        Console.WriteLine(Borders.Vert);
        Console.ResetColor();
    }

    public void PrintEmpty() => PrintRow(string.Empty);

    public string Center(string text)
        => text.PadLeft((InnerWidth + text.Length) / 2).PadRight(InnerWidth);

    public static UIPanel Default(int width = 40) => new(width);
}
