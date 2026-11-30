namespace Phrasia.Logika;

public class GameSession
{
    private readonly IProgressStore _store;
    private readonly ITextToSpeech _tts;
    public Level Level { get; }
    public UserProgress Progress { get; }

    public GameSession(Level level, UserProgress progress, IProgressStore store, ITextToSpeech tts)
    {
        Level = level ?? throw new ArgumentNullException(nameof(level));
        Progress = progress ?? throw new ArgumentNullException(nameof(progress));
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _tts = tts ?? throw new ArgumentNullException(nameof(tts));
    }

    public void Speak(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || !_tts.IsAvailable)
            return;

        _tts.Speak(text);
    }
}
