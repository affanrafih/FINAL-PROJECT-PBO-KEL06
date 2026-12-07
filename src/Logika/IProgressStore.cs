namespace Phrasia.Logika;

public interface IProgressStore
{
    UserProgress Load();
    void Save(UserProgress progress);
}