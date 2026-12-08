using Phrasia.Logika;

namespace Aplikasi;

public class ResultForm : Form
{
    private static readonly Font BodyFont = new("Segoe UI", 14);

    public ResultForm(Level level, LevelCompletedEventArgs result, int totalScore, bool hasNextLevel)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentNullException.ThrowIfNull(result);

        Text = "Phrasia - Hasil";
        ClientSize = new Size(760, 520);
        MinimumSize = new Size(700, 480);
        StartPosition = FormStartPosition.CenterScreen;
        Font = BodyFont;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            Padding = new Padding(24),
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        root.Controls.Add(MakeLabel($"Level {level.Number} selesai: {level.Title}",
            new Font("Segoe UI", 20, FontStyle.Bold)));
        root.Controls.Add(MakeLabel(StarText(result.Stars),
            new Font("Segoe UI", 36), Color.Goldenrod));
        root.Controls.Add(MakeLabel($"Bintang: {result.Stars} dari 3"));
        root.Controls.Add(MakeLabel($"Benar: {result.CorrectCount} dari {result.TotalQuestions}"));
        root.Controls.Add(MakeLabel($"Skor total: {totalScore}"));
        root.Controls.Add(MakeLabel(Message(result.Stars), BodyFont, Color.DimGray));

        var buttons = new FlowLayoutPanel { AutoSize = true, Margin = new Padding(0, 16, 0, 0) };

        var retry = MakeButton("Ulangi level", DialogResult.Retry);
        buttons.Controls.Add(retry);

        if (hasNextLevel)
            buttons.Controls.Add(MakeButton("Level berikutnya", DialogResult.OK));

        buttons.Controls.Add(MakeButton("Kembali ke menu", DialogResult.Cancel));
        root.Controls.Add(buttons);

        Controls.Add(root);
        AcceptButton = retry;
    }

    private static string StarText(int stars) =>
        new string('★', stars) + new string('☆', 3 - stars);

    private static string Message(int stars) => stars switch
    {
        3 => "Hebat! Hampir semua jawabanmu tepat.",
        2 => "Bagus! Baca lagi penjelasan soal yang salah, lalu coba lagi.",
        1 => "Ayo terus berlatih. Ulangi level ini untuk menambah bintang.",
        _ => "Belum ada yang tepat. Ulangi level dan perhatikan penjelasannya.",
    };

    private static Label MakeLabel(string text, Font? font = null, Color? color = null) => new()
    {
        Text = text,
        Font = font ?? BodyFont,
        ForeColor = color ?? SystemColors.ControlText,
        AutoSize = true,
        MaximumSize = new Size(700, 0),
        Margin = new Padding(0, 0, 0, 10),
    };

    private Button MakeButton(string text, DialogResult result)
    {
        var btn = new Button
        {
            Text = text,
            Font = BodyFont,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(6),
            DialogResult = result,
        };
        return btn;
    }
}