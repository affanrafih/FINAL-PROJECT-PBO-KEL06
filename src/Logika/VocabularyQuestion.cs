namespace Phrasia.Logika;

public class VocabularyQuestion : Question
{
    public string Word { get; }
    public string SpeechText { get; }

    public VocabularyQuestion(
        string prompt,
        string explanation,
        string word,
        string? speechText = null,
        int points = 10)
        : base(prompt, explanation, points)
    {
        if (string.IsNullOrWhiteSpace(word))
            throw new ArgumentException("Kata tidak boleh kosong.", nameof(word));

        Word = word.Trim();
        SpeechText = string.IsNullOrWhiteSpace(speechText) ? Word : speechText.Trim();
    }

    public override bool Evaluate(string answer)
    {
        if (string.IsNullOrWhiteSpace(answer))
            return false;

        return answer.Trim().Equals(Word, StringComparison.OrdinalIgnoreCase);
    }

    public override string BuildFeedback(bool isCorrect)
    {
        string feedback = base.BuildFeedback(isCorrect);

        return isCorrect
            ? feedback
            : $"{feedback} Kata yang benar: \"{Word}\".";
    }
}
