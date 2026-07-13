using System.Threading;
using _2048.Enum;
using _2048.Input;
using _2048.Localization;
using _2048.Rendering;
using _2048.Settings;
using _2048.Systems;

namespace _2048.Game;

public class GameEngine
{
    private readonly Board _board = new();
    private readonly ScoreSystem _scoreSystem;

    private int[]? _undoGrid;
    private int _undoScore;
    private bool _scoreSaved;
    private bool _wonAnnounced;

    public GameEngine()
    {
        var saveData = SaveSystem.Load();
        _scoreSystem = new ScoreSystem(saveData.BestScore);
    }

    public void Run(bool continueGame)
    {
        Console.Clear();

        if (continueGame && TryLoadActiveGame())
            RenderState();
        else
            StartNewGame();

        while (true)
        {
            var keyInfo = Console.ReadKey(true);

            if (keyInfo.Key == ConsoleKey.Escape)
                break;

            if (keyInfo.Key == ConsoleKey.R)
            {
                StartNewGame();
                continue;
            }

            if (keyInfo.Key == ConsoleKey.Z)
            {
                Undo();
                continue;
            }

            var direction = KeyboardInput.ReadDirection(keyInfo);
            if (direction == null)
                continue;

            if (!_board.CanMove())
                continue;

            SaveUndoSnapshot();

            var result = MoveEngine.Move(_board, direction.Value);
            if (result.Moved)
            {
                _scoreSystem.Add(result.ScoreGained);
                var spawned = _board.SpawnTile();
                PersistActive();
                RenderState(spawned);
            }
            else
            {
                _undoGrid = null;
                if (GameSettings.Instance.AnimationEnabled)
                    ConsoleRenderer.FlashInvalidMove(_board);
            }
        }

        PersistActive();
        Console.Clear();
        Console.ResetColor();
    }

    private void StartNewGame()
    {
        _board.Reset();
        _scoreSystem.Reset();
        _undoGrid = null;
        _scoreSaved = false;
        _wonAnnounced = false;
        PersistActive();
        RenderState();
    }

    private bool TryLoadActiveGame()
    {
        var save = SaveSystem.Load();
        if (!save.HasActiveGame || save.Grid is not { Length: Board.Size * Board.Size })
            return false;

        _board.LoadFromFlatArray(save.Grid);
        _scoreSystem.Reset();
        _scoreSystem.Add(save.Score);
        _undoGrid = null;
        _scoreSaved = false;
        _wonAnnounced = _board.HasWon();
        return true;
    }

    private void SaveUndoSnapshot()
    {
        _undoGrid = _board.ToFlatArray();
        _undoScore = _scoreSystem.Score;
    }

    private void Undo()
    {
        if (_undoGrid == null)
            return;

        _board.LoadFromFlatArray(_undoGrid);
        _scoreSystem.Reset();
        _scoreSystem.Add(_undoScore);
        _undoGrid = null;
        PersistActive();
        RenderState();
    }

    private void RenderState((int y, int x)? spawned = null)
    {
        string message = string.Empty;

        // Winning is a one-time toast, not a stop: the board stays playable afterwards (infinity mode).
        if (_board.HasWon() && !_wonAnnounced)
        {
            message = L.Get(L.GAME_WIN);
            _wonAnnounced = true;
        }

        bool gameOver = !_board.CanMove();
        if (gameOver)
        {
            message = L.Get(L.GAME_OVER);
            _undoGrid = null;
            ClearActiveGame();

            if (!_scoreSaved)
            {
                ScoreRepository.Add(_scoreSystem.Score);
                _scoreSaved = true;
            }
        }

        bool animate = spawned != null && GameSettings.Instance.AnimationEnabled;

        ConsoleRenderer.Render(_board, _scoreSystem.Score, _scoreSystem.BestScore, message, _undoGrid != null, animate ? spawned : null);

        if (animate)
        {
            Thread.Sleep(90);
            ConsoleRenderer.Render(_board, _scoreSystem.Score, _scoreSystem.BestScore, message, _undoGrid != null);
        }
    }

    private void PersistActive()
    {
        bool active = _board.CanMove();
        SaveSystem.Save(new SaveData
        {
            BestScore = _scoreSystem.BestScore,
            HasActiveGame = active,
            Score = active ? _scoreSystem.Score : 0,
            Grid = active ? _board.ToFlatArray() : null,
        });
    }

    private void ClearActiveGame()
    {
        SaveSystem.Save(new SaveData
        {
            BestScore = _scoreSystem.BestScore,
            HasActiveGame = false,
        });
    }
}
