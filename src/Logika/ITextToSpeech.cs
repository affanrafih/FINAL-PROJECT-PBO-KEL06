namespace Pharsia.Logika;

public interface ITextToSpeech
{
        bool IsAvailable { get; }
        void Speak(string text);
}