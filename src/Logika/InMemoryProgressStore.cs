namespace Phrasia.Logika;

public class InMemoryProgressStore : IProgressStore
{
    private UserProgress _progress = new UserProgress();

    public UserProgress Load() => _progress;

    public void Save(UserProgress progress) 
    {
        if (progress == null) throw new ArgumentNullException(nameof(progress));
        _progress = progress;
    }
}