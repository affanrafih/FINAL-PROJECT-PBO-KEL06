namespace Phrasia.Logika;

/// <summary>Data yang dikirim saat semua soal pada sebuah level selesai dijawab.</summary>
public class LevelCompletedEventArgs : EventArgs
{
    /// <summary>Jumlah jawaban benar.</summary>
    public int CorrectCount { get; }

    /// <summary>Jumlah soal pada level.</summary>
    public int TotalQuestions { get; }

    /// <summary>Bintang yang didapat (0 sampai 3).</summary>
    public int Stars { get; }

    public LevelCompletedEventArgs(int correctCount, int totalQuestions, int stars)
    {
        if (totalQuestions < 0)
            throw new ArgumentOutOfRangeException(nameof(totalQuestions), totalQuestions, "Jumlah soal tidak boleh negatif.");

        if (correctCount < 0 || correctCount > totalQuestions)
            throw new ArgumentOutOfRangeException(nameof(correctCount), correctCount, "Jumlah benar di luar rentang.");

        if (stars < 0 || stars > 3)
            throw new ArgumentOutOfRangeException(nameof(stars), stars, "Bintang harus 0 sampai 3.");

        CorrectCount = correctCount;
        TotalQuestions = totalQuestions;
        Stars = stars;
    }
}
