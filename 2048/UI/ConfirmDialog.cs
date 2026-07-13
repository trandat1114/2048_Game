using _2048.Localization;
using _2048.Settings;

namespace _2048.UI;

public static class ConfirmDialog
{
    private const int PanelWidth = 44;

    public static bool Show(string line1, string line2)
    {
        int selected = 1; // default to "No" so an accidental Enter never discards progress
        string[] options = [L.Get(L.CONFIRM_YES), L.Get(L.CONFIRM_NO)];

        Draw(line1, line2, options, selected);

        while (true)
        {
            var key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.DownArrow:
                    selected = 1 - selected;
                    Draw(line1, line2, options, selected);
                    break;

                case ConsoleKey.Enter:
                    return selected == 0;

                case ConsoleKey.Y:
                    return true;

                case ConsoleKey.N:
                case ConsoleKey.Escape:
                    return false;
            }
        }
    }

    private static void Draw(string line1, string line2, string[] options, int selected)
    {
        var panel = GameSettings.Instance.CreatePanel(PanelWidth);

        Console.Clear();
        Console.CursorVisible = false;

        panel.PrintTop();
        panel.PrintRow(string.Empty);
        panel.PrintRow($"  {line1}", ConsoleColor.Yellow);
        panel.PrintRow($"  {line2}", ConsoleColor.Yellow);
        panel.PrintRow(string.Empty);

        for (int i = 0; i < options.Length; i++)
        {
            bool isSelected = i == selected;
            string prefix = isSelected ? "  ► " : "    ";
            ConsoleColor fg = isSelected ? ConsoleColor.Yellow : ConsoleColor.White;
            panel.PrintRow($"{prefix}{options[i]}", fg);
        }

        panel.PrintRow(string.Empty);
        panel.PrintSep();
        panel.PrintRow($"  {L.Get(L.CONFIRM_HINT)}", ConsoleColor.Gray);
        panel.PrintBottom();
    }
}
