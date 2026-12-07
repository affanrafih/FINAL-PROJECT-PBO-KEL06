namespace Phrasia.Logika;

// Present tense
public static class Level1Questions
{
    public static List<Question> Create() => new()
    {
        // I
        new VocabularyQuestion(
            prompt: "Tuliskan kalimat yang didengar",
            explanation: "'I drink coffee every morning' berarti: 'Saya minum kopi setiap pagi'.",
            word: "I drink coffee every morning",
            speechText: "I drink coffee every morning",
            points: 10
        ),

        // They
        new VocabularyQuestion(
            prompt: "Tuliskan kalimat yang didengar",
            explanation: "'They play football every Sunday' berarti: 'Mereka bermain sepak bola setiap hari Minggu'.",
            word: "They play football every Sunday",
            speechText: "They play football every Sunday",
            points: 10
        ),

        // You
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (happening now).",
            explanation: "Present continuous: subject + am/is/are + verb-ing. 'You are studying English.'",
            orderedPhrases: new[] { "You", "are", "studying", "English" },
            points: 10
        ),

        // She
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (happening now).",
            explanation: "Present continuous: subject + am/is/are + verb-ing. 'She is waiting for the bus.'",
            orderedPhrases: new[] { "She", "is", "waiting", "for", "the", "bus" },
            points: 10
        ),

        // Dad
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (happening now).",
            explanation: "Present continuous: subject + am/is/are + verb-ing. 'Dad is fixing the car.'",
            orderedPhrases: new[] { "Dad", "is", "fixing", "the", "car" },
            points: 10
        ),

        // Our cat
        new ArrangeSentenceQuestion(
            prompt: "Arrange the words into a correct sentence (a habit).",
            explanation: "Present simple: for he/she/it, the verb takes -s. 'Our cat jumps onto our roof.'",
            orderedPhrases: new[] { "Our", "cat", "jumps", "onto", "our", "roof" },
            points: 10
        ),

        // He
        new CompleteSentenceQuestion(
            prompt: "He ___ to school every day.",
            explanation: "Untuk he/she/it dalam present simple, verb ditambah -s: 'He walks to school every day.'",
            choices: new[] { "walks", "walk", "walked" },
            correctIndex: 0,
            points: 10
        ),

        // We
        new CompleteSentenceQuestion(
            prompt: "We ___ watch TV in the morning.",
            explanation: "Untuk we/you/they, bentuk negatif present simple memakai 'don't' + verb dasar: 'We don't watch TV in the morning.'",
            choices: new[] { "doesn't", "don't", "didn't" },
            correctIndex: 1,
            points: 10
        ),

        // Andi
        new CompleteSentenceQuestion(
            prompt: "___ Andi practice piano every day?",
            explanation: "Andi = he/she/it, jadi pertanyaannya memakai 'Does' + verb dasar: 'Does Andi practice piano every day?'",
            choices: new[] { "Does", "Do", "Did" },
            correctIndex: 0,
            points: 10
        ),

        // Ms. Carol 
        new CompleteSentenceQuestion(
            prompt: "Ms. Carol ___ the mailbox every day.",
            explanation: "Ms. Carol = she, jadi verb ditambah -s: 'Ms. Carol checks the mailbox every day.'",
            choices: new[] { "check", "checked", "checks" },
            correctIndex: 2,
            points: 10
        ),
    };
}