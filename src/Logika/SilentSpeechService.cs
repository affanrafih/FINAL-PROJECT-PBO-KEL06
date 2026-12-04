namespace Pharsia.Logika;

public class SilentSpeechService : ITextToSpeech
{
    public bool IsAvailable => false;

    public void Speak(string text)
    {

    }
}