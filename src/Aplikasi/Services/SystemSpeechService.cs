using Phrasia.Logika;
using System.Speech.Synthesis;

namespace Aplikasi;

public class SystemSpeechService : ITextToSpeech, IDisposable
{
    private readonly SpeechSynthesizer? _synth;

    public bool IsAvailable { get; }

    public SystemSpeechService()
    {
        try
        {
            _synth = new SpeechSynthesizer();

            var english = _synth.GetInstalledVoices().FirstOrDefault(v => v.Enabled
                    && v.VoiceInfo.Culture.TwoLetterISOLanguageName == "en");
            
            if (english is not null)
            {
                _synth.SelectVoice(english.VoiceInfo.Name);
                IsAvailable = true;
            }
        }
        catch (Exception)
        {
            IsAvailable = false;
        }
    }

    public void Speak(string text)
    {
        if (!IsAvailable || _synth is null || string.IsNullOrWhiteSpace(text)) return;

        _synth.SpeakAsyncCancelAll(text);
        _synth.SpeakAsync(text);
    }

    public void Dispose() => _synth?.Dispose();
}
