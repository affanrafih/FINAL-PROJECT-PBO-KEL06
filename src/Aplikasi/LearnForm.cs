using Phrasia.Logika;

namespace Aplikasi;

public class LearnForm : Form
{
    private static readonly Font BodyFont = new("Segoe UI", 14);
    private static readonly Font PromptFont = new("Segoe UI", 18, FontStyle.Bold);

    private readonly GameSession _session;
    private readonly Label _lblHeader = new();
    private readonly Label _lblPrompt = new();
    private readonly FlowLayoutPanel _pnlAnswer = new();
    private readonly Label _lblFeedback = new();
    private readonly Button _btnListen = MakeButton("Dengar");
    private readonly Button _btnCheck = MakeButton("Periksa");
    private readonly Button _btnNext = MakeButton("Lanjut");

    private Question? _shown;                       // soal yang sedang tampil
    private readonly List<string> _arranged = new();
    private string? _selectedChoice;
    private TextBox? _txtAnswer;
    private int _questionNumber;
    private bool _answered;

    /// <summary>Terisi saat level selesai; dipakai untuk ResultForm.</summary>
    public LevelCompletedEventArgs? Result { get; private set; }

    public LearnForm(GameSession session)
    {
        _session = session ?? throw new ArgumentNullException(nameof(session));

        Text = "Phrasia - Belajar";
        ClientSize = new Size(1000, 620);
        MinimumSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = BodyFont;

        BuildLayout();

        _btnListen.Click += (_, _) => _session.Speak(GetSpeechText());
        _btnCheck.Click += OnCheckClick;
        _btnNext.Click += OnNextClick;

        _session.AnswerEvaluated += OnAnswerEvaluated;
        _session.LevelCompleted += OnLevelCompleted;
        FormClosed += (_, _) =>
        {
            _session.AnswerEvaluated -= OnAnswerEvaluated;
            _session.LevelCompleted -= OnLevelCompleted;
        };

        Shown += (_, _) =>
        {
            if (_session.ProgressWasReset)
                MessageBox.Show("Berkas progres rusak, jadi progres dimulai dari awal.");
        };

        ShowQuestion();
    }

    // ---------- tata letak ----------

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(20),
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // header
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // soal
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));    // area jawaban
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // umpan balik
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));        // tombol

        _lblHeader.AutoSize = true;
        _lblHeader.Margin = new Padding(0, 0, 0, 12);

        _lblPrompt.AutoSize = true;
        _lblPrompt.Font = PromptFont;
        _lblPrompt.MaximumSize = new Size(940, 0);
        _lblPrompt.Margin = new Padding(0, 0, 0, 12);

        _pnlAnswer.Dock = DockStyle.Fill;
        _pnlAnswer.AutoScroll = true;
        _pnlAnswer.WrapContents = true;

        _lblFeedback.AutoSize = true;
        _lblFeedback.MaximumSize = new Size(940, 0);
        _lblFeedback.Margin = new Padding(0, 8, 0, 8);

        var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        buttons.Controls.AddRange(new Control[] { _btnListen, _btnCheck, _btnNext });

        root.Controls.Add(_lblHeader, 0, 0);
        root.Controls.Add(_lblPrompt, 0, 1);
        root.Controls.Add(_pnlAnswer, 0, 2);
        root.Controls.Add(_lblFeedback, 0, 3);
        root.Controls.Add(buttons, 0, 4);
        Controls.Add(root);
    }

    private static Button MakeButton(string text) => new()
    {
        Text = text,
        Font = BodyFont,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        Padding = new Padding(10, 6, 10, 6),
        Margin = new Padding(6),
    };

    // ---------- menampilkan soal ----------

    private void ShowQuestion()
    {
        _shown = _session.CurrentQuestion;
        if (_shown is null) return;

        _questionNumber++;
        _answered = false;
        _selectedChoice = null;
        _txtAnswer = null;
        _arranged.Clear();

        foreach (Control c in _pnlAnswer.Controls.Cast<Control>().ToList())
        {
            _pnlAnswer.Controls.Remove(c);
            c.Dispose();
        }

        _pnlAnswer.Enabled = true;
        _lblFeedback.Text = string.Empty;
        _lblPrompt.Text = _shown.Prompt;
        _btnCheck.Enabled = true;
        _btnNext.Enabled = false;
        AcceptButton = _btnCheck;

        switch (_shown)
        {
            case ArrangeSentenceQuestion a: BuildArrange(a); break;
            case CompleteSentenceQuestion c: BuildChoices(c); break;
            case VocabularyQuestion: BuildTyping(); break;
        }

        UpdateHeader();
    }

    private void BuildArrange(ArrangeSentenceQuestion q)
    {
        var arrangedLabel = new Label
        {
            AutoSize = true,
            Text = "Susunanmu: ",
            Margin = new Padding(6, 14, 6, 6),
        };
        var phraseButtons = new List<Button>();

        foreach (string phrase in q.Phrases)
        {
            var btn = MakeButton(phrase);
            btn.Click += (_, _) =>
            {
                _arranged.Add(phrase);
                btn.Enabled = false;
                arrangedLabel.Text = "Susunanmu: " + string.Join(" ", _arranged);
            };
            phraseButtons.Add(btn);
            _pnlAnswer.Controls.Add(btn);
        }
        _pnlAnswer.SetFlowBreak(phraseButtons[^1], true);

        var reset = MakeButton("Ulang susunan");
        reset.Click += (_, _) =>
        {
            _arranged.Clear();
            foreach (var b in phraseButtons) b.Enabled = true;
            arrangedLabel.Text = "Susunanmu: ";
        };

        _pnlAnswer.Controls.Add(arrangedLabel);
        _pnlAnswer.SetFlowBreak(arrangedLabel, true);
        _pnlAnswer.Controls.Add(reset);
    }

    private void BuildChoices(CompleteSentenceQuestion q)
    {
        foreach (string choice in q.Choices)
        {
            var rb = new RadioButton
            {
                Text = choice,
                Font = BodyFont,
                AutoSize = true,
                Margin = new Padding(6),
            };
            rb.CheckedChanged += (_, _) =>
            {
                if (rb.Checked) _selectedChoice = choice;
            };
            _pnlAnswer.Controls.Add(rb);
            _pnlAnswer.SetFlowBreak(rb, true);
        }
    }

    private void BuildTyping()
    {
        var label = new Label { Text = "Ketik jawabanmu:", AutoSize = true, Margin = new Padding(6) };
        _txtAnswer = new TextBox { Font = BodyFont, Width = 360, Margin = new Padding(6) };
        _pnlAnswer.Controls.Add(label);
        _pnlAnswer.SetFlowBreak(label, true);
        _pnlAnswer.Controls.Add(_txtAnswer);
    }

    private void UpdateHeader() =>
        _lblHeader.Text = $"Level {_session.Level.Number} | Soal {_questionNumber}/{_session.Level.Questions.Count} | Skor {_session.Progress.TotalScore}";

    // ---------- membaca masukan siswa ----------

    private string GetAnswer() => _shown switch
    {
        ArrangeSentenceQuestion => string.Join(" ", _arranged),
        CompleteSentenceQuestion => _selectedChoice ?? string.Empty,
        VocabularyQuestion => _txtAnswer?.Text ?? string.Empty,
        _ => string.Empty,
    };

    private string GetSpeechText() => _shown switch
    {
        VocabularyQuestion v => v.SpeechText,
        ArrangeSentenceQuestion a => _answered ? a.CorrectSentence : string.Join(" ", _arranged),
        CompleteSentenceQuestion c => _answered ? c.CorrectAnswer : string.Join(", ", c.Choices),
        _ => string.Empty,
    };

    // ---------- tombol ----------

    private void OnCheckClick(object? sender, EventArgs e)
    {
        if (_answered) return;

        try
        {
            _session.Submit(GetAnswer());   // hasilnya datang lewat event AnswerEvaluated
        }
        catch (InvalidAnswerException ex)
        {
            _lblFeedback.ForeColor = Color.DarkOrange;
            _lblFeedback.Text = ex.Message;
        }
    }

    private void OnNextClick(object? sender, EventArgs e)
    {
        if (_session.IsFinished)
        {
            DialogResult = DialogResult.OK;   // pemanggil yang membuka ResultForm
            Close();
            return;
        }
        ShowQuestion();
    }

    // ---------- event dari GameSession ----------

    private void OnAnswerEvaluated(object? sender, AnswerEvaluatedEventArgs e)
    {
        _answered = true;
        _lblFeedback.ForeColor = e.IsCorrect ? Color.ForestGreen : Color.Firebrick;
        _lblFeedback.Text = e.IsCorrect ? $"{e.Feedback}  (+{e.PointsEarned} poin)" : e.Feedback;

        _pnlAnswer.Enabled = false;
        _btnCheck.Enabled = false;
        _btnNext.Text = _session.IsFinished ? "Lihat Hasil" : "Lanjut";
        _btnNext.Enabled = true;
        AcceptButton = _btnNext;
        UpdateHeader();
    }

    private void OnLevelCompleted(object? sender, LevelCompletedEventArgs e) => Result = e;
}