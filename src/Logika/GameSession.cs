namespace Phrasia.Logika;

public class GameSession : IDisposable
{
    private const double ThreeStarThreshold = 0.9;
    private const double TwoStarThreshold = 0.6;
    private readonly IProgressStore _store;
    private readonly ITextToSpeech _tts;
    private int _currentIndex;
    private bool _disposed;
    public event EventHandler<AnswerEvaluatedEventArgs>? AnswerEvaluated;
    public event EventHandler<LevelCompletedEventArgs>? LevelCompleted;
    public Level Level { get; }
    public UserProgress Progress { get; }
    public bool ProgressWasReset { get; private set; }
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

    public static GameSession Start(Level level, IProgressStore store, ITextToSpeech tts)
    {
        ArgumentNullException.ThrowIfNull(store);

        UserProgress progress;
        bool wasReset = false;

        try
        {
            progress = store.Load();
        }
        catch (ProgressFileCorruptException)
        {
            progress = new UserProgress();
            wasReset = true;
        }

        return new GameSession(level, progress, store, tts) { ProgressWasReset = wasReset };
    }

    public bool Submit(string answer)
    {
        ThrowIfDisposed();

        Question question = CurrentQuestion
            ?? throw new InvalidOperationException("Semua soal pada level ini sudah dijawab.");

        if (string.IsNullOrWhiteSpace(answer))
            throw new InvalidAnswerException("Jawaban tidak boleh kosong.");

        bool isCorrect = question.Evaluate(answer);

        if (isCorrect)
        {
            CorrectCount++;
            Progress.AddScore(question.Points);
        }

        LastFeedback = question.BuildFeedback(isCorrect);
        _currentIndex++;

        int pointsEarned = isCorrect ? question.Points : 0;
        OnAnswerEvaluated(new AnswerEvaluatedEventArgs(question, isCorrect, LastFeedback, pointsEarned));

        if (IsFinished)
            CompleteLevel();

        return isCorrect;
    }

    protected virtual void OnAnswerEvaluated(AnswerEvaluatedEventArgs e)
    {
        AnswerEvaluated?.Invoke(this, e);
    }

    protected virtual void OnLevelCompleted(LevelCompletedEventArgs e)
    {
        LevelCompleted?.Invoke(this, e);
    }

    public static int CalculateStars(int correctCount, int totalQuestions)
    {
        if (totalQuestions <= 0 || correctCount <= 0)
            return 0;

        double ratio = (double)correctCount / totalQuestions;

        if (ratio >= ThreeStarThreshold) return 3;
        if (ratio >= TwoStarThreshold) return 2;
        return 1;
    }

    private void CompleteLevel()
    {
        int total = Level.Questions.Count;
        int stars = CalculateStars(CorrectCount, total);

        if (stars > Progress.GetStars(Level.Number))
            Progress.SetStars(Level.Number, stars);

        OnLevelCompleted(new LevelCompletedEventArgs(CorrectCount, total, stars));
    }

    public void Speak(string text)
    {
        ThrowIfDisposed();

        if (string.IsNullOrWhiteSpace(text) || !_tts.IsAvailable)
            return;

        _tts.Speak(text);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        try
        {
            _store.Save(Progress);
        }
        finally
        {
            AnswerEvaluated = null;
            LevelCompleted = null;
            _disposed = true;
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}
