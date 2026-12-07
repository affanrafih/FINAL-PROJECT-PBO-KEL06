namespace Phrasia.Logika;

public static class Level1Questions
{
    public static List<Question> Create() => new()
    {

        new VocabularyQuestion(
            prompt: "soal",
            explanation: "penjelasana",
            word: "jawaban"
            speechText: "jawaban"
            points: 10
        ),


        new ArrangeSentenceQuestion(
            prompt: "Arrange the phrases into a correct sentence.",
            explanation: "The grammar rule behind the word order.",
            orderedPhrases: new[] { "1", "2", "3", "4." }
            points: 10
        ),


        new CompleteSentenceQuestion(
            prompt: "She ___ to school every day.",
            explanation: "this is an explanations",
            choices: new[] { "option_A", "option_b", "option_c" },
            correctIndex: 1
            points: 10
        ),

    };
}