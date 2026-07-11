using System.Text.Json;

namespace _2048.Systems;

public class SaveData
{
    public int BestScore { get; set; }
    public bool HasActiveGame { get; set; }
    public int Score { get; set; }
    public int[]? Grid { get; set; }
}

public static class SaveSystem
{
    private static readonly string SaveDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Game2048");

    private static readonly string SavePath = Path.Combine(SaveDir, "save.json");

    public static SaveData Load()
    {
        try
        {
            if (File.Exists(SavePath))
            {
                string json = File.ReadAllText(SavePath);
                var data = JsonSerializer.Deserialize<SaveData>(json);
                if (data != null)
                    return data;
            }
        }
        catch
        {
            // Corrupted or unreadable save file — fall back to defaults.
        }

        return new SaveData();
    }

    public static void Save(SaveData data)
    {
        try
        {
            Directory.CreateDirectory(SaveDir);
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SavePath, json);
        }
        catch
        {
            // Best-effort persistence — ignore write failures (e.g. read-only filesystem).
        }
    }
}
