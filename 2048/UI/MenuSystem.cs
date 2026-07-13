using _2048.Enum;
using _2048.Localization;
using _2048.Settings;

namespace _2048.UI;

public static class MenuSystem
{
    private const int PanelWidth = 44;

    public static MenuAction ShowMenu(bool hasActiveGame)
    {
        string[] items =
        [
            L.Get(L.MENU_NEW_GAME),
            L.Get(L.MENU_CONTINUE),
            L.Get(L.MENU_HIGH_SCORES),
            L.Get(L.MENU_SETTINGS),
            L.Get(L.MENU_QUIT),
        ];

        MenuAction[] actions =
        [
            MenuAction.NewGame,
            MenuAction.Continue,
            MenuAction.HighScores,
            MenuAction.Settings,
            MenuAction.Exit,
        ];

        bool[] selectable = [true, hasActiveGame, true, true, true];

        int selected = GetFirstSelectable(selectable);
        Draw(items, selectable, selected);

        while (true)
        {
            var key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    selected = Move(selected, -1, selectable);
                    Draw(items, selectable, selected);
                    break;

                case ConsoleKey.DownArrow:
                    selected = Move(selected, 1, selectable);
                    Draw(items, selectable, selected);
                    break;

                case ConsoleKey.Enter:
                    if (selectable[selected])
                        return actions[selected];
                    break;

                case ConsoleKey.Escape:
                    return MenuAction.Exit;
            }
        }
    }

    private static void Draw(string[] items, bool[] selectable, int selected)
    {
        var panel = GameSettings.Instance.CreatePanel(PanelWidth);

        Console.Clear();
        Console.CursorVisible = false;

        panel.PrintTop();
        panel.PrintTitle(L.Get(L.MENU_TITLE));
        panel.PrintSep();

        for (int i = 0; i < items.Length; i++)
        {
            bool isSelected = i == selected && selectable[i];
            string prefix = isSelected ? "  ► " : "    ";
            ConsoleColor fg = !selectable[i]
                ? ConsoleColor.DarkGray
                : isSelected ? ConsoleColor.Yellow : ConsoleColor.White;

            panel.PrintRow($"{prefix}{items[i]}", fg);
        }

        panel.PrintSep();
        panel.PrintRow($"  {L.Get(L.MENU_CTRL_HINT)}", ConsoleColor.Gray);
        panel.PrintBottom();
    }

    private static int GetFirstSelectable(bool[] selectable)
    {
        for (int i = 0; i < selectable.Length; i++)
            if (selectable[i]) return i;
        return 0;
    }

    private static int Move(int current, int delta, bool[] selectable)
    {
        int next = current;
        do
        {
            next = (next + delta + selectable.Length) % selectable.Length;
        } while (!selectable[next] && next != current);

        return next;
    }
}
