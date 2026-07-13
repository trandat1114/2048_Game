using _2048.Localization;
using _2048.UI;
using _2048.UI.Border;

namespace _2048.Settings;

public class GameSettings
{
    public static GameSettings Instance { get; private set; } = new();

    public Language     Language         { get; set; } = Language.English;
    public BorderStyle  BorderStyle      { get; set; } = BorderStyle.Double;
    public ConsoleColor PrimaryColor     { get; set; } = ConsoleColor.Cyan;
    public ConsoleColor AccentColor      { get; set; } = ConsoleColor.Yellow;
    public bool         AnimationEnabled { get; set; } = true;

    public string CurrentThemeName =>
        Array.Find(Themes.All, t =>
            t.Border  == BorderStyle &&
            t.Primary == PrimaryColor &&
            t.Accent  == AccentColor)?.Name ?? "Custom";

    public void Apply() { L.Current = Language; }

    public void ApplyTheme(Theme theme)
    {
        BorderStyle  = theme.Border;
        PrimaryColor = theme.Primary;
        AccentColor  = theme.Accent;
    }

    public static void Reset()
    {
        Instance = new GameSettings();
        Instance.Apply();
    }

    public UIPanel CreatePanel(int width = 44) => new(width, BorderStyle)
    {
        BorderColor  = PrimaryColor,
        TitleColor   = AccentColor,
        ContentColor = ConsoleColor.White,
    };

    public BorderSet GetBorderSet() => BorderStyles.Get(BorderStyle);
}
