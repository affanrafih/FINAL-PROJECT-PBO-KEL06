namespace Phrasia.Logika;

// Past tense
public static class Level2Questions
{
    public static List<Question> Create() => new()
    {
        
        new VocabularyQuestion(
            prompt: "Tuliskan kalimat yang didengar",
            explanation: "'My uncle bought a new bicycle last week' berarti: 'Paman saya membeli sepeda baru minggu lalu'. 'Bought' adalah bentuk lampau dari 'buy'.",
            word: "My uncle bought a new bicycle last week",
            speechText: "My uncle bought a new bicycle last week",
            points: 10
        ),

        
        new VocabularyQuestion(
            prompt: "Tuliskan kalimat yang didengar",
            explanation: "'We visited our grandmother in Bandung last month' berarti: 'Kami mengunjungi nenek kami di Bandung bulan lalu'.",
            word: "We visited our grandmother in Bandung last month",
            speechText: "We visited our grandmother in Bandung last month",
            points: 10
        ),

        
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (it was happening at that time).",
            explanation: "Past continuous: subject + was/were + verb-ing. 'The students were singing a song.'",
            orderedPhrases: new[] { "The", "students", "were", "singing", "a", "song" },
            points: 10
        ),

        
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (it was happening at that time).",
            explanation: "Past continuous: subject + was/were + verb-ing. 'My sister was painting a picture.'",
            orderedPhrases: new[] { "My", "sister", "was", "painting", "a", "picture" },
            points: 10
        ),

        
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (it was happening at that time).",
            explanation: "Past continuous: subject + was/were + verb-ing. 'I was cleaning my room.'",
            orderedPhrases: new[] { "I", "was", "cleaning", "my", "room" },
            points: 10
        ),

        
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (a finished event).",
            explanation: "Past simple: subject + verb-2. 'Our teacher gave us homework.'",
            orderedPhrases: new[] { "Our", "teacher", "gave", "us", "homework" },
            points: 10
        ),

        
        new CompleteSentenceQuestion(
            prompt: "My brother ___ his phone at the cafe last night.",
            explanation: "'Last night' menunjukkan masa lampau, jadi memakai verb-2: 'My brother lost his phone at the cafe last night.'",
            choices: new[] { "lost", "loses", "lose" },
            correctIndex: 0,
            points: 10
        ),

        
        new CompleteSentenceQuestion(
            prompt: "I ___ finish my homework on time last week.",
            explanation: "Bentuk negatif past simple memakai 'didn't' + verb dasar: 'I didn't finish my homework on time last week.'",
            choices: new[] { "don't", "wasn't", "didn't" },
            correctIndex: 2,
            points: 10
        ),

        
        new CompleteSentenceQuestion(
            prompt: "___ the tourists visit the museum two days ago?",
            explanation: "Pertanyaan past simple memakai 'Did' + verb dasar untuk semua subjek: 'Did the tourists visit the museum two days ago?'",
            choices: new[] { "Do", "Did", "Were" },
            correctIndex: 1,
            points: 10
        ),

        
        new CompleteSentenceQuestion(
            prompt: "Mr. Budi ___ a letter to his friend last week.",
            explanation: "'Last week' menunjukkan masa lampau. 'Write' adalah kata kerja tak beraturan, bentuk lampaunya 'wrote': 'Mr. Budi wrote a letter to his friend last week.'",
            choices: new[] { "writes", "written", "wrote" },
            correctIndex: 2,
            points: 10
        ),
    };
}