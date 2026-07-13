using _2048.Enum;
using _2048.Game;
using _2048.Localization;
using _2048.Settings;
using _2048.Systems;
using _2048.UI;

try { Console.OutputEncoding = System.Text.Encoding.UTF8; } catch { }

if (OperatingSystem.IsWindows())
{
    try
    {
        Console.SetWindowSize(48, 24);
        Console.SetBufferSize(48, 24);
    }
    catch
    {
        // Terminal may not support resize — proceed with current size.
    }
}

try { Console.CursorVisible = false; } catch { }

SettingsSerializer.Load(GameSettings.Instance);
GameSettings.Instance.Apply();

while (true)
{
    bool hasActiveGame = SaveSystem.Load().HasActiveGame;
    var action = MenuSystem.ShowMenu(hasActiveGame);

    switch (action)
    {
        case MenuAction.NewGame:
            bool confirmed = !hasActiveGame || ConfirmDialog.Show(L.Get(L.CONFIRM_NEW_GAME_1), L.Get(L.CONFIRM_NEW_GAME_2));
            if (confirmed)
                new GameEngine().Run(continueGame: false);
            break;

        case MenuAction.Continue:
            new GameEngine().Run(continueGame: true);
            break;

        case MenuAction.HighScores:
            HighScoreMenu.Show();
            break;

        case MenuAction.Settings:
            SettingsMenu.Show();
            SettingsSerializer.Save(GameSettings.Instance);
            break;

        case MenuAction.Exit:
            Console.ResetColor();
            Console.Clear();
            return;
    }
}
