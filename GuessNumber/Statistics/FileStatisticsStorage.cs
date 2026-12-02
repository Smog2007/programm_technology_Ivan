using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace GuessNumber.Statistics;

public sealed class FileStatisticsStorage : IStatisticsStorage
{
    private readonly string _path;
    private readonly List<GameResult> _cache;

    public FileStatisticsStorage(string path)
    {
        _path = path;
        _cache = LoadFromFile();
    }

    public void Add(GameResult result)
    {
        _cache.Add(result);
        File.WriteAllText(_path,
            JsonSerializer.Serialize(_cache, new JsonSerializerOptions { WriteIndented = true }));
    }

    public IReadOnlyList<GameResult> GetAll() => _cache;

    private List<GameResult> LoadFromFile()
    {
        if (!File.Exists(_path)) return new List<GameResult>();
        try
        {
            return JsonSerializer.Deserialize<List<GameResult>>(File.ReadAllText(_path))
                   ?? new List<GameResult>();
        }
        catch
        {
            return new List<GameResult>();
        }
    }
}