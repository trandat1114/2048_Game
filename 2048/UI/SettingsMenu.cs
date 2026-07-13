using _2048.Localization;
using _2048.Settings;
using _2048.UI.Border;

namespace _2048.UI;

public static class SettingsMenu
{
    private const int PanelWidth = 44;
    private const int RowCount = 6;

    private static readonly (ConsoleColor Color, string Name)[] Palette =
    [
        (ConsoleColor.Cyan,        "Cyan"),
        (ConsoleColor.White,       "White"),
        (ConsoleColor.Green,       "Green"),
        (ConsoleColor.Magenta,     "Magenta"),
        (ConsoleColor.Yellow,      "Yellow"),
        (ConsoleColor.Red,         "Red"),
        (ConsoleColor.Blue,        "Blue"),
        (ConsoleColor.Gray,        "Gray"),
        (ConsoleColor.DarkCyan,    "Dark Cyan"),
        (ConsoleColor.DarkGreen,   "Dark Green"),
        (ConsoleColor.DarkMagenta, "Dark Magenta"),
    ];

    private static int _selected;

    public static void Show()
    {
        _selected = 0;
        Console.CursorVisible = false;
        Draw();

        while (true)
        {
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.UpArrow:
                    _selected = (_selected - 1 + RowCount) % RowCount;
                    Draw();
                    break;

                case ConsoleKey.DownArrow:
                    _selected = (_selected + 1) % RowCount;
                    Draw();
                    break;

                case ConsoleKey.LeftArrow:
                    Step(-1);
                    Draw();
                    break;

                case ConsoleKey.RightArrow:
                case ConsoleKey.Enter:
                case ConsoleKey.Spacebar:
                    Step(1);
                    Draw();
                    break;

                case ConsoleKey.R:
                    GameSettings.Reset();
                    Draw();
                    break;

                case ConsoleKey.Escape:
                    return;
            }
        }
    }

    private static void Step(int delta)
    {
        var s = GameSettings.Instance;
        switch (_selected)
        {
            case 0:
                s.Language = s.Language == Language.English ? Language.Vietnamese : Language.English;
                s.Apply();
                break;

            case 1:
                int cur = Array.FindIndex(Themes.All, t => t.Name == s.CurrentThemeName);
                cur = cur < 0 ? (delta > 0 ? 0 : Themes.All.Length - 1)
                              : (cur + delta + Themes.All.Length) % Themes.All.Length;
                s.ApplyTheme(Themes.All[cur]);
                break;

            case 2:
                s.PrimaryColor = CyclePalette(s.PrimaryColor, delta);
                break;

            case 3:
                s.AccentColor = CyclePalette(s.AccentColor, delta);
                break;

            case 4:
                s.BorderStyle = (BorderStyle)(((int)s.BorderStyle + delta + 4) % 4);
                break;

            case 5:
                s.AnimationEnabled = !s.AnimationEnabled;
                break;
        }
    }

    private static ConsoleColor CyclePalette(ConsoleColor current, int delta)
    {
        int i = Array.FindIndex(Palette, p => p.Color == current);
        return Palette[(i < 0 ? 0 : i + delta + Palette.Length) % Palette.Length].Color;
    }

    private static string PaletteName(ConsoleColor c)
    {
        var p = Array.Find(Palette, p => p.Color == c);
        return p.Name ?? c.ToString();
    }

    private static void Draw()
    {
        Console.Clear();
        var s = GameSettings.Instance;
        var panel = s.CreatePanel(PanelWidth);

        panel.PrintTop();
        panel.PrintTitle(L.Get(L.SETTINGS_TITLE));
        panel.PrintSep();

        string langVal = s.Language == Language.English ? "[English]/Tieng Viet" : "English/[Tieng Viet]";
        PrintRow(panel, 0, L.Get(L.SETTINGS_LANGUAGE), langVal);

        PrintRow(panel, 1, L.Get(L.SETTINGS_THEME), s.CurrentThemeName);
        PrintRow(panel, 2, L.Get(L.SETTINGS_PRIMARY), PaletteName(s.PrimaryColor));
        PrintRow(panel, 3, L.Get(L.SETTINGS_ACCENT), PaletteName(s.AccentColor));
        PrintRow(panel, 4, L.Get(L.SETTINGS_BORDER), s.BorderStyle.ToString());
        PrintRow(panel, 5, L.Get(L.SETTINGS_ANIMATION), s.AnimationEnabled ? "On" : "Off");

        panel.PrintSep();
        panel.PrintRow($"  {L.Get(L.SETTINGS_HINT_1)}", ConsoleColor.Gray);
        panel.PrintRow($"  {L.Get(L.SETTINGS_HINT_2)}", ConsoleColor.Gray);
        panel.PrintBottom();
    }

    private static void PrintRow(UIPanel panel, int idx, string label, string value)
    {
        bool selected = idx == _selected;
        string prefix = selected ? "► " : "  ";
        ConsoleColor fg = selected ? ConsoleColor.Yellow : ConsoleColor.White;
        panel.PrintRow($" {prefix}{label,-14}: {value}", fg);
    }
}
