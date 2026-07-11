using System.Text.Json;
using System.Text.Json.Serialization;
using _2048.Localization;
using _2048.UI.Border;

namespace _2048.Settings;

public static class SettingsSerializer
{
    private static readonly JsonSerializerOptions _opts = new()
    {
        WriteIndented = true,
        Converters    = { new JsonStringEnumConverter() },
    };

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Game2048", "settings.json");

    private sealed class Dto
    {
        public string Language         { get; set; } = "English";
        public string BorderStyle      { get; set; } = "Double";
        public string PrimaryColor     { get; set; } = "Cyan";
        public string AccentColor      { get; set; } = "Yellow";
        public bool   AnimationEnabled { get; set; } = true;
    }

    public static void Save(GameSettings s)
    {
        try
        {
            string dir = Path.GetDirectoryName(FilePath)!;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            var dto = new Dto
            {
                Language         = s.Language.ToString(),
                BorderStyle      = s.BorderStyle.ToString(),
                PrimaryColor     = s.PrimaryColor.ToString(),
                AccentColor      = s.AccentColor.ToString(),
                AnimationEnabled = s.AnimationEnabled,
            };
            File.WriteAllText(FilePath, JsonSerializer.Serialize(dto, _opts));
        }
        catch
        {
            // Best-effort persistence — game is fully functional without it.
        }
    }

    public static void Load(GameSettings s)
    {
        if (!File.Exists(FilePath)) return;

        try
        {
            var dto = JsonSerializer.Deserialize<Dto>(File.ReadAllText(FilePath), _opts);
            if (dto is null) return;

            if (System.Enum.TryParse<Language>(dto.Language, out var lang)) s.Language = lang;
            if (System.Enum.TryParse<BorderStyle>(dto.BorderStyle, out var bs)) s.BorderStyle = bs;
            if (System.Enum.TryParse<ConsoleColor>(dto.PrimaryColor, out var pc)) s.PrimaryColor = pc;
            if (System.Enum.TryParse<ConsoleColor>(dto.AccentColor, out var ac)) s.AccentColor = ac;
            s.AnimationEnabled = dto.AnimationEnabled;
            s.Apply();
        }
        catch
        {
            // Corrupt/outdated file — leave defaults intact.
        }
    }
}
