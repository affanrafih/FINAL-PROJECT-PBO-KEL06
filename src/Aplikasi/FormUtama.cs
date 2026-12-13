using Phrasia.Logika;

namespace Aplikasi;

/// <summary>
/// Layar awal dan layar pilih level (wireframe 1 dan 2) dalam satu form.
/// Hanya merangkai layar; logika permainan ada di proyek Logika (K7).
/// </summary>
public class FormUtama : Form
{
    private static readonly Font BodyFont = new("Segoe UI", 14);

    // Judul level sesuai proposal. Tambah "Future" setelah bank soal Level 4 ada.
    private static readonly string[] LevelTitles = { "Present", "Past", "Present Perfect" };

    // Dua dependency diterima dari luar lewat konstruktor (DI, K4).
    private readonly IProgressStore _store;
    private readonly ITextToSpeech _tts;

    private readonly FlowLayoutPanel _pnlHome = NewPanel();
    private readonly FlowLayoutPanel _pnlLevels = NewPanel();
    private readonly Label _lblProgress = new();
    private readonly Label _lblHowTo = new();

    public FormUtama(IProgressStore store, ITextToSpeech tts)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _tts = tts ?? throw new ArgumentNullException(nameof(tts));

        Text = "Phrasia";
        ClientSize = new Size(900, 600);
        MinimumSize = new Size(800, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = BodyFont;

        BuildHome();
        Controls.Add(_pnlHome);
        Controls.Add(_pnlLevels);
        ShowHome();
    }

    // ---------- layar 1: awal ----------

    private void BuildHome()
    {
        _pnlHome.Controls.Add(MakeLabel("PHRASIA", new Font("Segoe UI", 32, FontStyle.Bold)));
        _pnlHome.Controls.Add(MakeLabel("Grammar & Vocabulary untuk kelas 8", new Font("Segoe UI", 16)));
        _pnlHome.Controls.Add(MakeLabel("Halo! Ayo berlatih menyusun dan melengkapi kalimat Bahasa Inggris."));

        _lblProgress.Font = BodyFont;
        _lblProgress.AutoSize = true;
        _lblProgress.ForeColor = Color.DimGray;
        _lblProgress.Margin = new Padding(0, 8, 0, 20);
        _pnlHome.Controls.Add(_lblProgress);

        _lblHowTo.Font = BodyFont;
        _lblHowTo.AutoSize = true;
        _lblHowTo.MaximumSize = new Size(800, 0);
        _lblHowTo.Visible = false;
        _lblHowTo.Margin = new Padding(0, 0, 0, 16);
        _lblHowTo.Text =
            "Cara memakai:\n" +
            "1. Pilih level (satu level untuk satu tense).\n" +
            "2. Susun frasa menjadi kalimat yang benar, atau pilih/ketik jawaban yang tepat.\n" +
            "3. Tekan Dengar untuk mendengar kalimat atau kata.\n" +
            "4. Tekan Periksa, baca penjelasannya, lalu tekan Lanjut.\n" +
            "5. Di akhir level kamu mendapat bintang. Progres tersimpan otomatis.";
        _pnlHome.Controls.Add(_lblHowTo);

        var buttons = new FlowLayoutPanel { AutoSize = true };
        var start = MakeButton("Mulai Belajar");
        var howTo = MakeButton("Cara Memakai");
        var exit = MakeButton("Keluar");

        start.Click += (_, _) => ShowLevels();
        howTo.Click += (_, _) => _lblHowTo.Visible = !_lblHowTo.Visible;
        exit.Click += (_, _) => Close();

        buttons.Controls.AddRange(new Control[] { start, howTo, exit });
        _pnlHome.Controls.Add(buttons);

        AcceptButton = start;
    }

    private void ShowHome()
    {
        RefreshProgress();
        _pnlLevels.Visible = false;
        _pnlHome.Visible = true;
    }

    private void RefreshProgress()
    {
        UserProgress p = LoadProgress();
        _lblProgress.Text =
            $"Skor total: {p.TotalScore}   |   Level selesai: {p.CompletedLevelCount} dari {UserProgress.MaxLevels}";
    }

    // ---------- layar 2: pilih level ----------

    // Dibangun ulang tiap ditampilkan, supaya bintang selalu terbaru.
    private void ShowLevels()
    {
        UserProgress progress = LoadProgress();

        foreach (Control c in _pnlLevels.Controls.Cast<Control>().ToList())
        {
            _pnlLevels.Controls.Remove(c);
            c.Dispose();
        }

        _pnlLevels.Controls.Add(MakeLabel("Pilih Level", new Font("Segoe UI", 24, FontStyle.Bold)));

        for (int n = 1; n <= LevelTitles.Length; n++)
        {
            int number = n;
            bool unlocked = progress.IsLevelUnlocked(number);
            var btn = MakeButton(unlocked
                ? $"Level {number}: {LevelTitles[number - 1]}   {StarText(progress.GetStars(number))}"
                : $"Level {number}: terkunci");
            btn.MinimumSize = new Size(520, 56);
            btn.Enabled = unlocked;
            btn.Click += (_, _) =>
            {
                PlayLevel(number);
                ShowLevels();               // kembali ke daftar dengan bintang terbaru
            };
            _pnlLevels.Controls.Add(btn);
        }

        var back = MakeButton("Kembali");
        back.Click += (_, _) => ShowHome();
        _pnlLevels.Controls.Add(back);

        _pnlHome.Visible = false;
        _pnlLevels.Visible = true;
        CancelButton = back;
    }

    // ---------- alur belajar ----------

    private void PlayLevel(int number)
    {
        while (true)
        {
            Level level = CreateLevel(number);
            LevelCompletedEventArgs? result;
            int totalScore;

            using (var session = GameSession.Start(level, _store, _tts))
            {
                using var learn = new LearnForm(session);
                learn.ShowDialog(this);
                result = learn.Result;
                totalScore = session.Progress.TotalScore;
            }   // Dispose() di sini menyimpan progres lewat IProgressStore

            if (result is null)
                return;                     // jendela ditutup sebelum level selesai

            bool hasNext = number < LevelTitles.Length;
            using var form = new ResultForm(level, result, totalScore, hasNext);
            DialogResult choice = form.ShowDialog(this);

            if (choice == DialogResult.Retry)
                continue;                   // ulangi level yang sama
            if (choice == DialogResult.OK && hasNext)
            {
                number++;                   // level berikutnya
                continue;
            }
            return;                         // kembali ke pilih level
        }
    }

    // Merakit Level dari bank soal. Dibuat baru tiap dipanggil, jadi frasa diacak ulang saat mengulang.
    private static Level CreateLevel(int number)
    {
        IEnumerable<Question> questions = number switch
        {
            1 => Level1Questions.Create(),
            2 => Level2Questions.Create(),
            _ => Level3Questions.Create(),
        };

        var level = new Level(LevelTitles[number - 1], number);
        foreach (Question q in questions)
            level.AddQuestion(q);
        return level;
    }

    private UserProgress LoadProgress()
    {
        try { return _store.Load(); }
        catch (ProgressFileCorruptException) { return new UserProgress(); }
    }

    // ---------- pembuat kontrol ----------

    private static FlowLayoutPanel NewPanel() => new()
    {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoScroll = true,
        Padding = new Padding(30),
    };

    private static string StarText(int stars) =>
        new string('★', stars) + new string('☆', 3 - stars);

    private static Label MakeLabel(string text, Font? font = null) => new()
    {
        Text = text,
        Font = font ?? BodyFont,
        AutoSize = true,
        MaximumSize = new Size(800, 0),
        Margin = new Padding(0, 0, 0, 10),
    };

    private static Button MakeButton(string text) => new()
    {
        Text = text,
        Font = BodyFont,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Padding = new Padding(10, 6, 10, 6),
        Margin = new Padding(6),
    };
}