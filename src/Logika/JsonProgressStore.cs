using System.Text.Json;

namespace Phrasia.Logika;

public class JsonProgressStore : IProgressStore
{
    private readonly string _path;

    public JsonProgressStore(string path)
    {
        _path = path;
    }

    public UserProgress Load()
    {
        if (!File.Exists(_path)) return new UserProgress(); 

        try
        {
            string json = File.ReadAllText(_path);

            ProgressData? data = JsonSerializer.Deserialize<ProgressData>(json);

            if (data == null) return new UserProgress();

            return UserProgress.Restore(data.TotalScore, data.Stars);
        }
        catch (JsonException ex)
        {
            throw new ProgressFileCorruptException("The progress file format is corrupted: " + _path, ex);
        }
        catch (ArgumentException ex)
        {
            throw new ProgressFileCorruptException("The contents of the progress file are invalid: " + _path, ex);
        }
    }

    public void Save(UserProgress progress) 
    {
        if (progress == null) throw new ArgumentNullException(nameof(progress));

       string? folder = Path.GetDirectoryName(_path);
       if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

        ProgressData data = new ProgressData();
        data.TotalScore = progress.TotalScore;
        data.Stars = new Dictionary<int, int>(progress.StarsByLevel);

        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(data, options);

        File.WriteAllText(_path, json);
    }

    private class ProgressData
    {
        public int TotalScore { get; set; }
        public Dictionary<int, int> Stars { get; set; } = new Dictionary<int, int>();
    }
}