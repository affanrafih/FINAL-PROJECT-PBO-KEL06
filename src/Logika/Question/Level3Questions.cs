namespace Phrasia.Logika;

// Future tense
public static class Level3Questions
{
    public static List<Question> Create() => new()
    {
        
        new VocabularyQuestion(
            prompt: "Tuliskan kalimat yang didengar",
            explanation: "'My parents will travel to Bali next month' berarti: 'Orang tua saya akan bepergian ke Bali bulan depan'.",
            word: "My parents will travel to Bali next month",
            speechText: "My parents will travel to Bali next month",
            points: 10
        ),

        
        new VocabularyQuestion(
            prompt: "Tuliskan kalimat yang didengar",
            explanation: "'The new teacher will arrive at eight tomorrow morning' berarti: 'Guru baru akan tiba jam delapan besok pagi'.",
            word: "The new teacher will arrive at eight tomorrow morning",
            speechText: "The new teacher will arrive at eight tomorrow morning",
            points: 10
        ),

        
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (it will be in progress at that time).",
            explanation: "Future continuous: subject + will be + verb-ing. 'The children will be playing games.'",
            orderedPhrases: new[] { "The", "children", "will", "be", "playing", "games" },
            points: 10
        ),

        
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (it will be in progress at that time).",
            explanation: "Future continuous: subject + will be + verb-ing. 'My neighbor will be repairing his motorcycle.'",
            orderedPhrases: new[] { "My", "neighbor", "will", "be", "repairing", "his", "motorcycle" },
            points: 10
        ),

        
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (it will be in progress at that time).",
            explanation: "Future continuous: subject + will be + verb-ing. 'We will be waiting for you.'",
            orderedPhrases: new[] { "We", "will", "be", "waiting", "for", "you" },
            points: 10
        ),

        
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (a future plan).",
            explanation: "Future simple: subject + will + base verb. 'The bakery will open a new branch.'",
            orderedPhrases: new[] { "The", "bakery", "will", "open", "a", "new", "branch" },
            points: 10
        ),


        new CompleteSentenceQuestion(
            prompt: "Dina ___ her exam results tomorrow.",
            explanation: "'Tomorrow' menunjukkan masa depan, jadi memakai 'will' + verb dasar: 'Dina will receive her exam results tomorrow.'",
            choices: new[] { "received", "will receive", "has received" },
            correctIndex: 1,
            points: 10
        ),


        new CompleteSentenceQuestion(
            prompt: "I ___ go to the party tonight because I am tired.",
            explanation: "Bentuk negatif future simple memakai 'won't' (will not) + verb dasar: 'I won't go to the party tonight.'",
            choices: new[] { "won't", "didn't", "don't" },
            correctIndex: 0,
            points: 10
        ),


        new CompleteSentenceQuestion(
            prompt: "___ it rain this afternoon?",
            explanation: "Pertanyaan future simple diawali 'Will' + subjek + verb dasar: 'Will it rain this afternoon?'",
            choices: new[] { "Did", "Does", "Will" },
            correctIndex: 2,
            points: 10
        ),


        new CompleteSentenceQuestion(
            prompt: "By this time tomorrow, they ___ on the beach.",
            explanation: "'By this time tomorrow' berarti kegiatan sedang berlangsung di waktu itu, jadi memakai future continuous: 'they will be sunbathing on the beach.'",
            choices: new[] { "were sunbathing", "will be sunbathing", "sunbathed" },
            correctIndex: 1,
            points: 10
        ),
    };
}