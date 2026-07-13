using System.Text.Json;

namespace _2048.Systems;

public static class ScoreRepository
{
    private const int MaxEntries = 20;

    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Game2048", "highscores.json");

    public static void Add(int score)
    {
        var entries = GetAll();
        entries.Add(new ScoreEntry { Score = score, PlayedAt = DateTime.Now });
        entries = entries.OrderByDescending(e => e.Score).Take(MaxEntries).ToList();

        try
        {
            string dir = Path.GetDirectoryName(FilePath)!;
            Directory.CreateDirectory(dir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(entries, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
            // Best-effort persistence — ignore write failures.
        }
    }

    public static List<ScoreEntry> GetAll()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var data = JsonSerializer.Deserialize<List<ScoreEntry>>(File.ReadAllText(FilePath));
                if (data != null)
                    return data.OrderByDescending(e => e.Score).ToList();
            }
        }
        catch
        {
            // Corrupted file — start fresh.
        }

        return [];
    }
}
