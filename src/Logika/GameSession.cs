namespace Phrasia.Logika;

public class GameSession
{
    private readonly IProgressStore _store;
    private readonly ITextToSpeech _tts;
    private int _currentIndex;
    public Level Level { get; }
    public UserProgress Progress { get; }
    public int CorrectCount { get; private set; }
    public string LastFeedback { get; private set; } = string.Empty;
    public bool IsFinished => _currentIndex >= Level.Questions.Count;
    public Question? CurrentQuestion => IsFinished ? null : Level.Questions[_currentIndex];

    public GameSession(Level level, UserProgress progress, IProgressStore store, ITextToSpeech tts)
    {
        Level = level ?? throw new ArgumentNullException(nameof(level));
        Progress = progress ?? throw new ArgumentNullException(nameof(progress));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _tts = tts ?? throw new ArgumentNullException(nameof(tts));
    }

    public bool Submit(string answer)
    {
        Question question = CurrentQuestion
            ?? throw new InvalidOperationException("Semua soal pada level ini sudah dijawab.");

        bool isCorrect = question.Evaluate(answer);

        if (isCorrect)
        {
            CorrectCount++;
            Progress.AddScore(question.Points);
        }

        LastFeedback = question.BuildFeedback(isCorrect);
        _currentIndex++;

        return isCorrect;
    }

    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || !_tts.IsAvailable)
            return;

        _tts.Speak(text);
    }
}
