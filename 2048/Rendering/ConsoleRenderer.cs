using System.Threading;
using _2048.Game;
using _2048.Localization;
using _2048.Settings;
using _2048.UI.Border;

namespace _2048.Rendering;

public static class ConsoleRenderer
{
    private const int CellWidth = 6;
    private const int PanelWidth = 44;
    private static readonly int BoardWidth = Board.Size * (CellWidth + 1) + 1;
    private static readonly int BoardPad = Math.Max(0, (PanelWidth - BoardWidth) / 2);

    public static void Render(Board board, int score, int bestScore, string message, bool canUndo, (int y, int x)? highlight = null)
    {
        var settings = GameSettings.Instance;
        var header = settings.CreatePanel(PanelWidth);
        var footer = settings.CreatePanel(PanelWidth);

        Console.SetCursorPosition(0, 0);
        Console.CursorVisible = false;

        header.PrintTop();
        header.PrintTitle(L.Get(L.MENU_TITLE));
        header.PrintSep();
        header.PrintRow($"  {L.Get(L.GAME_SCORE)}: {score}    {L.Get(L.GAME_BEST)}: {bestScore}");
        header.PrintBottom();

        Console.WriteLine();
        DrawBoard(board, highlight, flashBorder: false);
        Console.WriteLine();

        footer.PrintTop();
        string moveHint = L.Get(L.GAME_MOVE_HINT) + (canUndo ? L.Get(L.GAME_UNDO_HINT) : string.Empty);
        footer.PrintRow($"  {moveHint}", ConsoleColor.Gray);
        footer.PrintRow($"  {L.Get(L.GAME_ACTION_HINT)}", ConsoleColor.Gray);
        footer.PrintRow($"  {message}", ConsoleColor.Yellow);
        footer.PrintBottom();
    }

    public static void FlashInvalidMove(Board board)
    {
        DrawBoard(board, null, flashBorder: true);
        Thread.Sleep(70);
        DrawBoard(board, null, flashBorder: false);
    }

    private static void DrawBoard(Board board, (int y, int x)? highlight, bool flashBorder)
    {
        var bs = GameSettings.Instance.GetBorderSet();
        ConsoleColor borderColor = flashBorder ? ConsoleColor.Red : GameSettings.Instance.PrimaryColor;
        string pad = new(' ', BoardPad);

        string top = BuildGridLine(bs, bs.TopLeft, bs.TeeDown, bs.TopRight);
        string sep = BuildGridLine(bs, bs.TeeRight, bs.Cross, bs.TeeLeft);
        string bottom = BuildGridLine(bs, bs.BotLeft, bs.TeeUp, bs.BotRight);

        Console.SetCursorPosition(0, 6);
        Console.ForegroundColor = borderColor;
        Console.WriteLine(pad + top);

        for (int y = 0; y < Board.Size; y++)
        {
            Console.ForegroundColor = borderColor;
            Console.Write(pad + bs.Vert);

            for (int x = 0; x < Board.Size; x++)
            {
                int value = board.Grid[y, x].Value;
                string text = value == 0 ? string.Empty : value.ToString();
                int padLeft = (CellWidth - text.Length) / 2;
                int padRight = CellWidth - text.Length - padLeft;
                bool isHighlighted = highlight is { } h && h.y == y && h.x == x;

                Console.ForegroundColor = borderColor;
                Console.Write(new string(' ', padLeft));

                if (isHighlighted)
                {
                    Console.BackgroundColor = ColorTheme.GetColor(value);
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                else
                {
                    Console.ForegroundColor = ColorTheme.GetColor(value);
                }

                Console.Write(text);
                Console.ResetColor();
                Console.ForegroundColor = borderColor;
                Console.Write(new string(' ', padRight));
                Console.Write(bs.Vert);
            }

            Console.WriteLine();
            Console.ForegroundColor = borderColor;
            Console.WriteLine(pad + (y == Board.Size - 1 ? bottom : sep));
        }

        Console.ResetColor();
    }

    private static string BuildGridLine(BorderSet bs, char left, char joint, char right)
        => left + string.Join(joint.ToString(), Enumerable.Repeat(new string(bs.Horiz, CellWidth), Board.Size)) + right;
}
