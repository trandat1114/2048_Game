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
    public const string MENU_TITLE        = nameof(MENU_TITLE);
    public const string MENU_NEW_GAME     = nameof(MENU_NEW_GAME);
    public const string MENU_CONTINUE     = nameof(MENU_CONTINUE);
    public const string MENU_HIGH_SCORES  = nameof(MENU_HIGH_SCORES);
    public const string MENU_SETTINGS     = nameof(MENU_SETTINGS);
    public const string MENU_QUIT         = nameof(MENU_QUIT);
    public const string MENU_CTRL_HINT    = nameof(MENU_CTRL_HINT);

    // Gameplay
    public const string GAME_SCORE        = nameof(GAME_SCORE);
    public const string GAME_BEST         = nameof(GAME_BEST);
    public const string GAME_MOVE_HINT    = nameof(GAME_MOVE_HINT);
    public const string GAME_UNDO_HINT    = nameof(GAME_UNDO_HINT);
    public const string GAME_ACTION_HINT  = nameof(GAME_ACTION_HINT);
    public const string GAME_WIN          = nameof(GAME_WIN);
    public const string GAME_OVER         = nameof(GAME_OVER);

    // Settings
    public const string SETTINGS_TITLE      = nameof(SETTINGS_TITLE);
    public const string SETTINGS_LANGUAGE   = nameof(SETTINGS_LANGUAGE);
    public const string SETTINGS_THEME      = nameof(SETTINGS_THEME);
    public const string SETTINGS_PRIMARY    = nameof(SETTINGS_PRIMARY);
    public const string SETTINGS_ACCENT     = nameof(SETTINGS_ACCENT);
    public const string SETTINGS_BORDER     = nameof(SETTINGS_BORDER);
    public const string SETTINGS_ANIMATION  = nameof(SETTINGS_ANIMATION);
    public const string SETTINGS_HINT_1     = nameof(SETTINGS_HINT_1);
    public const string SETTINGS_HINT_2     = nameof(SETTINGS_HINT_2);

    // High Scores
    public const string HS_TITLE  = nameof(HS_TITLE);
    public const string HS_EMPTY  = nameof(HS_EMPTY);
    public const string HS_HINT   = nameof(HS_HINT);

    // Confirm dialog
    public const string CONFIRM_NEW_GAME_1 = nameof(CONFIRM_NEW_GAME_1);
    public const string CONFIRM_NEW_GAME_2 = nameof(CONFIRM_NEW_GAME_2);
    public const string CONFIRM_YES         = nameof(CONFIRM_YES);
    public const string CONFIRM_NO          = nameof(CONFIRM_NO);
    public const string CONFIRM_HINT        = nameof(CONFIRM_HINT);

    private static readonly Dictionary<Language, Dictionary<string, string>> _strings = new()
    {
        [Language.English] = new()
        {
            [MENU_TITLE]       = "2048",
            [MENU_NEW_GAME]    = "New Game",
            [MENU_CONTINUE]    = "Continue",
            [MENU_HIGH_SCORES] = "High Scores",
            [MENU_SETTINGS]    = "Settings",
            [MENU_QUIT]        = "Quit",
            [MENU_CTRL_HINT]   = "↑↓ Select   Enter Confirm   ESC Exit",

            [GAME_SCORE]       = "Score",
            [GAME_BEST]        = "Best",
            [GAME_MOVE_HINT]   = "↑↓←→ / WASD: Move",
            [GAME_UNDO_HINT]   = "   Z: Undo",
            [GAME_ACTION_HINT] = "R: Restart   ESC: Menu",
            [GAME_WIN]         = "You Win!",
            [GAME_OVER]        = "Game Over!",

            [SETTINGS_TITLE]     = "SETTINGS",
            [SETTINGS_LANGUAGE]  = "Language",
            [SETTINGS_THEME]     = "Theme Preset",
            [SETTINGS_PRIMARY]   = "Primary Color",
            [SETTINGS_ACCENT]    = "Accent Color",
            [SETTINGS_BORDER]    = "Border Style",
            [SETTINGS_ANIMATION] = "Animations",
            [SETTINGS_HINT_1]    = "↑↓ Select   ←→/Enter Change",
            [SETTINGS_HINT_2]    = "R Reset   ESC Back",

            [HS_TITLE] = "HIGH SCORES",
            [HS_EMPTY] = "No scores yet -- go play!",
            [HS_HINT]  = "ESC Back",

            [CONFIRM_NEW_GAME_1] = "A saved game is in progress.",
            [CONFIRM_NEW_GAME_2] = "Start a new game and discard it?",
            [CONFIRM_YES]        = "Yes",
            [CONFIRM_NO]         = "No",
            [CONFIRM_HINT]       = "↑↓ Select   Enter Confirm   ESC Cancel",
        },
        [Language.Vietnamese] = new()
        {
            [MENU_TITLE]       = "2048",
            [MENU_NEW_GAME]    = "Ván Mới",
            [MENU_CONTINUE]    = "Tiếp Tục",
            [MENU_HIGH_SCORES] = "Điểm Cao",
            [MENU_SETTINGS]    = "Cài Đặt",
            [MENU_QUIT]        = "Thoát",
            [MENU_CTRL_HINT]   = "↑↓ Chọn   Enter Xác nhận   ESC Thoát",

            [GAME_SCORE]       = "Điểm",
            [GAME_BEST]        = "Cao nhất",
            [GAME_MOVE_HINT]   = "↑↓←→ / WASD: Di chuyển",
            [GAME_UNDO_HINT]   = "   Z: Hoàn tác",
            [GAME_ACTION_HINT] = "R: Chơi lại   ESC: Menu",
            [GAME_WIN]         = "Bạn đã thắng!",
            [GAME_OVER]        = "Trò chơi kết thúc!",

            [SETTINGS_TITLE]     = "CÀI ĐẶT",
            [SETTINGS_LANGUAGE]  = "Ngôn ngữ",
            [SETTINGS_THEME]     = "Giao diện",
            [SETTINGS_PRIMARY]   = "Màu chính",
            [SETTINGS_ACCENT]    = "Màu nhấn",
            [SETTINGS_BORDER]    = "Kiểu viền",
            [SETTINGS_ANIMATION] = "Hiệu ứng",
            [SETTINGS_HINT_1]    = "↑↓ Chọn   ←→/Enter Đổi",
            [SETTINGS_HINT_2]    = "R Mặc định   ESC Quay lại",

            [HS_TITLE] = "ĐIỂM CAO",
            [HS_EMPTY] = "Chưa có điểm -- chơi ngay!",
            [HS_HINT]  = "ESC Quay lại",

            [CONFIRM_NEW_GAME_1] = "Đang có một ván chơi đã lưu.",
            [CONFIRM_NEW_GAME_2] = "Bắt đầu ván mới và bỏ ván đó?",
            [CONFIRM_YES]        = "Có",
            [CONFIRM_NO]         = "Không",
            [CONFIRM_HINT]       = "↑↓ Chọn   Enter Xác nhận   ESC Hủy",
        }
    };
}
