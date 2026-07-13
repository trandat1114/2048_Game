using _2048.Localization;
using _2048.Settings;
using _2048.Systems;

namespace _2048.UI;

public static class HighScoreMenu
{
    private const int PanelWidth = 44;
    private const int MaxDisplay = 10;

    public static void Show()
    {
        var entries = ScoreRepository.GetAll().Take(MaxDisplay).ToList();
        var panel = GameSettings.Instance.CreatePanel(PanelWidth);

        Console.Clear();
        Console.CursorVisible = false;

        panel.PrintTop();
        panel.PrintTitle(L.Get(L.HS_TITLE));
        panel.PrintSep();

        if (entries.Count == 0)
        {
            panel.PrintRow($"  {L.Get(L.HS_EMPTY)}", ConsoleColor.Gray);
        }
        else
        {
            for (int i = 0; i < entries.Count; i++)
            {
                var e = entries[i];
                string row = $"  {i + 1,2}. {e.Score,-8} {e.PlayedAt:yyyy-MM-dd HH:mm}";
                ConsoleColor fg = i == 0 ? ConsoleColor.Yellow : ConsoleColor.White;
                panel.PrintRow(row, fg);
            }
        }

        panel.PrintSep();
        panel.PrintRow($"  {L.Get(L.HS_HINT)}", ConsoleColor.Gray);
        panel.PrintBottom();

        while (Console.ReadKey(true).Key != ConsoleKey.Escape) { }
    }
}
