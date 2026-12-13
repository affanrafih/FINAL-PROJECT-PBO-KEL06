using Phrasia.Logika;

namespace Aplikasi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // 1. Tentukan tempat menyimpan progres: %AppData%\Phrasia\progress.json
        string path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Phrasia", "progress.json");
        IProgressStore store = new JsonProgressStore(path);

        // 2. Pilih suara: suara Windows, atau cadangan yang diam
        ITextToSpeech tts = new SystemSpeechService();
        if (!tts.IsAvailable) tts = new SilentSpeechService();

        // menaplikasikannya ke from utama
        Application.Run(new FormUtama(store, tts));

        // setelah form utama ditutup, bersihkan sumber daya yang dipakai
        (tts as IDisposable)?.Dispose();
    }
}