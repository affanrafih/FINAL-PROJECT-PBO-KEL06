namespace Phrasia.Logika;

public class Level
{
    //kkm
    public const double PassRatio = 0.6;

    private readonly List<Question> _questions = new();

    public string Title { get; }
    public int Number { get; }
    public IReadOnlyList<Question> Questions => _questions;

    //konstruktor
    public Level(string title) : this(title, 1)
    {
    }

    public Level(string title, int number)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Judul level tidak boleh kosong.", nameof(title));
        if (number < 1)
            throw new ArgumentOutOfRangeException(nameof(number), "Nomor level minimal 1.");

        Title = title.Trim();
        Number = number;
    }

    public void AddQuestion(Question q)
    {
        _questions.Add(q ?? throw new ArgumentNullException(nameof(q)));
    }

    //cek benar berapa
    public bool IsCompleted(int correctCount)
    {
        if (correctCount < 0 || correctCount > _questions.Count)
            throw new ArgumentOutOfRangeException(nameof(correctCount),
                "Jumlah benar harus antara 0 dan jumlah soal.");

        if (_questions.Count == 0)
            return false;

        return (double)correctCount / _questions.Count >= PassRatio;
    }
}