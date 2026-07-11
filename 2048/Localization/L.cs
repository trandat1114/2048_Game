namespace _2048.Localization;

public static class L
{
    public static Language Current { get; set; } = Language.English;

    public static string Get(string key)
    {
        if (_strings.TryGetValue(Current, out var dict) && dict.TryGetValue(key, out var val))
            return val;
        return _strings[Language.English].GetValueOrDefault(key, key);
    }

    // Menu
    public const string MENU_TITLE      = nameof(MENU_TITLE);
    public const string MENU_NEW_GAME   = nameof(MENU_NEW_GAME);
    public const string MENU_CONTINUE   = nameof(MENU_CONTINUE);
    public const string MENU_SETTINGS   = nameof(MENU_SETTINGS);
    public const string MENU_QUIT       = nameof(MENU_QUIT);
    public const string MENU_CTRL_HINT  = nameof(MENU_CTRL_HINT);

    // Gameplay
    public const string GAME_SCORE      = nameof(GAME_SCORE);
    public const string GAME_BEST       = nameof(GAME_BEST);
    public const string GAME_CONTROLS   = nameof(GAME_CONTROLS);
    public const string GAME_UNDO_HINT  = nameof(GAME_UNDO_HINT);
    public const string GAME_WIN        = nameof(GAME_WIN);
    public const string GAME_OVER       = nameof(GAME_OVER);

    // Settings
    public const string SETTINGS_TITLE      = nameof(SETTINGS_TITLE);
    public const string SETTINGS_LANGUAGE   = nameof(SETTINGS_LANGUAGE);
    public const string SETTINGS_THEME      = nameof(SETTINGS_THEME);
    public const string SETTINGS_PRIMARY    = nameof(SETTINGS_PRIMARY);
    public const string SETTINGS_ACCENT     = nameof(SETTINGS_ACCENT);
    public const string SETTINGS_BORDER     = nameof(SETTINGS_BORDER);
    public const string SETTINGS_ANIMATION  = nameof(SETTINGS_ANIMATION);
    public const string SETTINGS_HINT       = nameof(SETTINGS_HINT);

    private static readonly Dictionary<Language, Dictionary<string, string>> _strings = new()
    {
        [Language.English] = new()
        {
            [MENU_TITLE]     = "2048",
            [MENU_NEW_GAME]  = "New Game",
            [MENU_CONTINUE]  = "Continue",
            [MENU_SETTINGS]  = "Settings",
            [MENU_QUIT]      = "Quit",
            [MENU_CTRL_HINT] = "Up/Down: Select   Enter: Confirm   ESC: Exit",

            [GAME_SCORE]     = "Score",
            [GAME_BEST]      = "Best",
            [GAME_CONTROLS]  = "WASD/Arrows: Move  R: Restart  ESC: Menu",
            [GAME_UNDO_HINT] = "  Z: Undo",
            [GAME_WIN]       = "You Win! Press R to restart, ESC for menu.",
            [GAME_OVER]      = "Game Over! Press R to restart, ESC for menu.",

            [SETTINGS_TITLE]     = "SETTINGS",
            [SETTINGS_LANGUAGE]  = "Language",
            [SETTINGS_THEME]     = "Theme Preset",
            [SETTINGS_PRIMARY]   = "Primary Color",
            [SETTINGS_ACCENT]    = "Accent Color",
            [SETTINGS_BORDER]    = "Border Style",
            [SETTINGS_ANIMATION] = "Animations",
            [SETTINGS_HINT]      = "Up/Down: Select  Left/Right/Enter: Change  R: Reset  ESC: Back",
        },
        [Language.Vietnamese] = new()
        {
            [MENU_TITLE]     = "2048",
            [MENU_NEW_GAME]  = "Ván Mới",
            [MENU_CONTINUE]  = "Tiếp Tục",
            [MENU_SETTINGS]  = "Cài Đặt",
            [MENU_QUIT]      = "Thoát",
            [MENU_CTRL_HINT] = "Trên/Dưới: Chọn   Enter: Xác nhận   ESC: Thoát",

            [GAME_SCORE]     = "Điểm",
            [GAME_BEST]      = "Cao nhất",
            [GAME_CONTROLS]  = "WASD/Mũi tên: Di chuyển  R: Chơi lại  ESC: Menu",
            [GAME_UNDO_HINT] = "  Z: Hoàn tác",
            [GAME_WIN]       = "Bạn đã thắng! Nhấn R để chơi lại, ESC để về menu.",
            [GAME_OVER]      = "Trò chơi kết thúc! Nhấn R để chơi lại, ESC để về menu.",

            [SETTINGS_TITLE]     = "CÀI ĐẶT",
            [SETTINGS_LANGUAGE]  = "Ngôn ngữ",
            [SETTINGS_THEME]     = "Giao diện",
            [SETTINGS_PRIMARY]   = "Màu chính",
            [SETTINGS_ACCENT]    = "Màu nhấn",
            [SETTINGS_BORDER]    = "Kiểu viền",
            [SETTINGS_ANIMATION] = "Hiệu ứng",
            [SETTINGS_HINT]      = "Trên/Dưới: Chọn  Trái/Phải/Enter: Đổi  R: Mặc định  ESC: Quay lại",
        }
    };
}
