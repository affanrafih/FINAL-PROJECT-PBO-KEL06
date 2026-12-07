namespace Phrasia.Logika;

public class UserProgress
{
    //max level dan stars
    public const int MaxLevels = 3;
    public const int MaxStars = 3;

    private readonly Dictionary<int, int> _stars = new();

    public int TotalScore { get; private set; }

    // Readonly stars
    public IReadOnlyDictionary<int, int> StarsByLevel => new Dictionary<int, int>(_stars);

    public int CompletedLevelCount => _stars.Count(pair => pair.Value > 0);

    public bool AllLevelsCompleted => CompletedLevelCount == MaxLevels;

    public void AddScore(int points)
    {
        if (points < 0)
            throw new ArgumentOutOfRangeException(nameof(points), "Poin tidak boleh negatif.");

        TotalScore += points;
    }

    public void SetStars(int levelNumber, int stars)
    {
        ValidateLevel(levelNumber);
        if (stars < 0 || stars > MaxStars)
            throw new ArgumentOutOfRangeException(nameof(stars), $"Bintang harus 0 sampai {MaxStars}.");

        _stars[levelNumber] = stars;
    }

    public int GetStars(int levelNumber)
    {
        ValidateLevel(levelNumber);
        return _stars.TryGetValue(levelNumber, out int stars) ? stars : 0;
    }

    //kalau udah selesai di star
    public bool IsLevelCompleted(int levelNumber) => GetStars(levelNumber) > 0;

    //semua level bisa sdipilih hhanya ketika sudah selesai level nya
    public bool IsLevelUnlocked(int levelNumber)
        => levelNumber >= 1 && levelNumber <= MaxLevels;

    //recall data
    public static UserProgress Restore(int totalScore, IReadOnlyDictionary<int, int> stars)
    {
        ArgumentNullException.ThrowIfNull(stars);

        var progress = new UserProgress();
        try
        {
            progress.AddScore(totalScore);
            foreach (var pair in stars)
                progress.SetStars(pair.Key, pair.Value);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            throw new ArgumentException("Data progres yang tersimpan tidak valid.", ex);
        }

        return progress;
    }

    private static void ValidateLevel(int levelNumber)
    {
        if (levelNumber < 1 || levelNumber > MaxLevels)
            throw new ArgumentOutOfRangeException(nameof(levelNumber),
                $"Nomor level harus 1 sampai {MaxLevels}.");
    }
}