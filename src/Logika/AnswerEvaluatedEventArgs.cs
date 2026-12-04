namespace Phrasia.Logika;

/// <summary>Data yang dikirim saat sebuah jawaban selesai dinilai.</summary>
public class AnswerEvaluatedEventArgs : EventArgs
{
    /// <summary>Soal yang baru dinilai.</summary>
    public Question Question { get; }

    /// <summary>True bila jawaban benar.</summary>
    public bool IsCorrect { get; }

    /// <summary>Umpan balik edukatif untuk ditampilkan ke siswa.</summary>
    public string Feedback { get; }

    /// <summary>Poin yang didapat dari jawaban ini (0 bila salah).</summary>
    public int PointsEarned { get; }

    public AnswerEvaluatedEventArgs(Question question, bool isCorrect, string feedback, int pointsEarned)
    {
        Question = question ?? throw new ArgumentNullException(nameof(question));
        Feedback = feedback ?? throw new ArgumentNullException(nameof(feedback));

        if (pointsEarned < 0)
            throw new ArgumentOutOfRangeException(nameof(pointsEarned), pointsEarned, "Poin tidak boleh negatif.");

        IsCorrect = isCorrect;
        PointsEarned = pointsEarned;
    }
}
