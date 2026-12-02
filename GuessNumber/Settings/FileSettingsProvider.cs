using System.IO;
using System.Text.Json;

namespace GuessNumber.Settings;

public sealed class FileSettingsProvider : ISettingsProvider
{
    private readonly string _path;

    public FileSettingsProvider(string path) => _path = path;

    public GameSettings Load()
    {
        if (!File.Exists(_path)) return new GameSettings();
        try
        {
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<GameSettings>(json) ?? new GameSettings();
        }
        catch
        {
            return new GameSettings();   // битый файл — не падаем
        }
    }

    public void Save(GameSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_path, json);
    }
}