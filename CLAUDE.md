# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```bash
dotnet build                 # Build solution
dotnet run --project 2048    # Run game
```

No test projects exist — verified through manual play-testing. This is an interactive console app: `Console.ReadKey(true)` requires a real console handle, so running it with redirected/piped stdin (e.g. `dotnet run < /dev/null`) throws `System.IO.IOException` on the first `Console.Clear()` — this is expected, not a bug.

## Architecture

**2048** is a console ASCII-rendered 2048 clone in C# (.NET 10, `RootNamespace=_2048`). Entry point is `Program.cs`, which sets the console window/buffer to **48×24** (Windows), loads persisted settings, and enters the menu loop. Unlike a typical `Microsoft.NET.Sdk` console project, `ImplicitUsings` does **not** pull in `System.Threading` — any file using `Thread.Sleep` needs an explicit `using System.Threading;`.

### Execution Flow

`Program.cs` → `SettingsSerializer.Load()` → loop: `MenuSystem.ShowMenu()` → dispatch on `MenuAction`:
- `NewGame` → if a save is already active, `UI/ConfirmDialog.cs` asks to confirm discarding it first (defaults to "No" — an accidental Enter never loses progress); then `new GameEngine().Run(continueGame: false)`
- `Continue` → `new GameEngine().Run(continueGame: true)`
- `HighScores` → `HighScoreMenu.Show()`
- `Settings` → `SettingsMenu.Show()` → `SettingsSerializer.Save()`
- `Exit` → clear console and return

### Game Loop (`Game/GameEngine.cs`)

Turn-based and single-threaded — blocks on `Console.ReadKey(true)` each turn (no separate render/input threads, unlike a real-time game loop). Per keypress:
- **WASD / arrow keys** → `MoveEngine.Move()` → per row/column: Compress → Merge → Compress
- **Z** → single-level undo (a board+score snapshot is taken before every move; cleared after undo, after a no-op move, or at game end)
- **R** → restart
- **Esc** → return to the main menu; if the game isn't over, the board is persisted so `Continue` can resume it

**Infinity mode:** reaching `Board.WinValue` (2048) does **not** stop play. `_wonAnnounced` gates a one-time "You Win!" toast (`RenderState()`); movement stays unblocked and `PersistActive()`/the high-score save both key off `Board.CanMove()` alone (not `HasWon()`), so a won-but-still-movable board keeps auto-saving as an active/continuable session. The only real stop condition is `!Board.CanMove()` — a full board with no legal merges — which is when the score actually gets written to `ScoreRepository` and the active save is cleared. Loading a `Continue`d game that already contains a 2048+ tile sets `_wonAnnounced = true` up front so the toast doesn't re-fire on resume.

### Key Models (`Game/`)

- **Board** — `Tile[4,4]` grid (`Board.Size`, `Board.WinValue=2048`). `SpawnTile()` returns the spawned `(y,x)` or `null` (used to drive the spawn animation). `ToFlatArray()`/`LoadFromFlatArray()` serialize/restore the grid — used by both save-to-disk and in-memory undo snapshots.
- **Tile** — struct wrapping `int Value`; `IsEmpty` when 0.
- **MoveEngine** — static; for each row/column, extracts an `int[]` in the given `Direction`, slides it (compress → merge adjacent equals → compress), writes it back. Returns `MoveResult { Moved, ScoreGained }`.

### Settings & Persistence

Three independent JSON files under `%AppData%\Game2048\`:
- **settings.json** (`Settings/SettingsSerializer.cs`) — `Language`, `BorderStyle`, `PrimaryColor`, `AccentColor`, `AnimationEnabled`. Loaded once at startup; saved after `SettingsMenu` closes.
- **save.json** (`Systems/SaveSystem.cs`) — `BestScore` (always kept) plus `HasActiveGame`/`Score`/`Grid` (only while `Board.CanMove()`; cleared once the board is actually full with no legal moves — winning alone does not clear it, see infinity mode above). This is what powers the menu's `Continue` item and the `NewGame` overwrite confirmation.
- **highscores.json** (`Systems/ScoreRepository.cs`) — top 20 `ScoreEntry{Score, PlayedAt}`, appended by `GameEngine` exactly once per finished game (guarded by a `_scoreSaved` flag, since a game-over state can render more than once — e.g. the spawn-animation's second pass). `HighScoreMenu` displays the top 10.

`GameSettings.Instance` is a singleton (mirrors the sibling FlappyBird_Game project's pattern): `Apply()` syncs `Language` → `L.Current`; `ApplyTheme()` sets Border/Primary/Accent atomically; `CreatePanel(width)` returns a themed `UIPanel`; `CurrentThemeName` resolves to a `Themes.All` preset name or `"Custom"` when colors/border don't match any preset.

### UI Engine (`UI/`)

`UIPanel` + `BorderSet`/`BorderStyle`/`BorderStyles` (`UI/Border/`) — `Build*`/`Print*` API for bordered panels. `BorderStyle`: `Double | Single | Rounded | ASCII`. `BorderSet` carries all 11 box-drawing glyphs a style needs, including the 4-way grid joints `TeeDown`/`TeeUp`/`Cross` (e.g. `╦`/`╩`/`╬` for Double) used to draw the game board as a true themed grid, not just single rectangular panels.

**Dynamic border rule:** never hardcode border characters anywhere (including the board grid) — always go through `GameSettings.Instance.GetBorderSet()` or `GameSettings.Instance.CreatePanel()`, so `BorderStyle`/`PrimaryColor` changes in Settings are reflected everywhere.

`MenuSystem` / `SettingsMenu` / `HighScoreMenu` / `ConfirmDialog` are full-redraw screens (`Console.Clear()` on every state change) — unlike `GameEngine`'s in-place renderer below.

### Rendering (`Rendering/ConsoleRenderer.cs`)

- Panel width is fixed at 44 columns; the console window is forced to 48×24 in `Program.cs`. Keep any new/changed localized string under ~40 chars (`InnerWidth` minus the conventional 2-space row prefix) — a longer string gets silently truncated by `UIPanel.PrintRow`/`BuildRow`, which is exactly what caused the footer clipping bug fixed in this file's history. When wording won't fit, split it across an extra panel row rather than widening the panel past the console width.
- Per-frame layout: header panel (title + score, rows 0–4) → blank row → board grid (rows 6–14) → blank row → footer panel (move hint + action hint + message, rows 16–20).
- The board grid is drawn with `GameSettings.Instance.GetBorderSet()` (`TeeDown`/`Cross`/`TeeUp` for the row joints) and `PrimaryColor` (or red, while flashing), via `ConsoleRenderer.BuildGridLine` — so it now respects the same theme as every other panel.
- `Render()` repaints in place via `SetCursorPosition(0,0)` plus fixed-width padded rows (no per-frame `Console.Clear()`), so nothing flickers and stale characters never leak through, since every row is padded to `InnerWidth`.
- `FlashInvalidMove()` redraws just the board rows with a red border for ~70ms as "shake" feedback on a no-op move.
- Tile foreground colors are keyed by value via `Rendering/ColorTheme.cs`, independent of the border theme.
- Spawn animation: the newly spawned tile renders highlighted (inverted colors) for ~90ms, then a second normal-render pass follows — driven from `GameEngine`, gated by `GameSettings.Instance.AnimationEnabled`.

### Localization (`Localization/`)

`L.Current` (`Language`: `English`/`Vietnamese`) + `L.Get(key)`, falling back to English. All user-facing strings go through `const string` keys declared in `L.cs` — never hardcode raw UI strings. Directional hints use arrow glyphs (`↑↓←→`) instead of spelling out "Up/Down/Left/Right" in either language, both to match the game's own key legend and to keep hint strings short enough to fit the panel width above.

### Namespace Layout

```
_2048 (RootNamespace)
├── Enum/           Direction, MenuAction
├── Game/           Board, Tile, MoveEngine, GameEngine
├── Input/          KeyboardInput
├── Rendering/       ConsoleRenderer, ColorTheme
├── UI/             MenuSystem, SettingsMenu, HighScoreMenu, ConfirmDialog, UIPanel, Border/
├── Settings/       GameSettings, SettingsSerializer, Theme, Themes
├── Localization/   L, Language
└── Systems/        SaveSystem, ScoreSystem, ScoreEntry, ScoreRepository
```

## Development Roadmap

See `KeHoach_PhatTrien_Game_2048_CSharp_ASCII_Console.md` (Vietnamese) for the original phased plan. Phase 0–2 (core engine, ASCII renderer), the menu/settings/localization/undo/save-continue work (Phase 3 + the multilingual part of Phase 5), and Infinite Mode (Phase 5) are complete. Not yet implemented: Time Attack, Replay, AI Solver (Expectimax) — the remaining Phase 5 items.

A sibling project, `FlappyBird_Game/` (one directory up), is the source of the UI/Settings/Localization architecture ported into this repo — check there for the fuller-featured version of these same patterns (audio, fonts, high scores, AI modes) before reinventing something similar here.
