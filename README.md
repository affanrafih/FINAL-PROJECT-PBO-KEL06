# Phrasia

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): https://github.com/affanrafih/FINAL-PROJECT-PBO-KEL06/releases/tag/v1.0.0

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| Galih Arsandy Tawakal | 5025251074 | Gandywa |
| Khen Patra Yabes Sianipar | 5025251227 | Arkeinea |
| Affan Rafi Habibie | 5025251265 | affnrafih |

## Ide dan pembeda

- Ide dalam satu kalimat: Program pembelajaran Bahasa Inggris dengan dasar Listening/Mendengarkan.
- Apa yang membuatnya berbeda dari aplikasi serupa lain: Menggunakan metode Listening/Mendengarkan agar pengguna dapat membiasakan diri dengan mendengarkan bahasa inggris.

## Untuk guru

- Mata pelajaran dan jenjang: Bahasa Inggris
- Tujuan belajar: Setelah memakai aplikasi, siswa dapat (1) menyusun frasa acak menjadi kalimat yang benar pada tense yang dipelajari, (2) memilih bentuk kata kerja yang tepat untuk melengkapi kalimat dan membaca alasannya, dan (3) mendengarkan kalimat bahasa Inggris lewat Text to Speech lalu menuliskannya.
- Cakupan materi (dan sumber rujukannya): Materi materi disini seputar Tenses Tenses yang ada didalam Bahasa Inggris, soal soal berikut telah dirangkum dan diambil melalui referensi https://learnenglish.britishcouncil.org/
- Cara menjalankan dan memakai:
  1. Unduh zip dari halaman Releases (lihat Tautan), ekstrak, lalu jalankan `Aplikasi.exe`. Perlu Windows 10 atau 11 64-bit; tidak perlu Visual Studio dan tidak perlu memasang .NET.
  2. Di layar awal tekan **Mulai Belajar**, pilih level. Tombol **Cara Memakai** menampilkan petunjuk singkat.
  3. Jawab soal: klik frasa untuk menyusun kalimat (**Ulang susunan** untuk mengulang), pilih satu jawaban, atau ketik kalimat yang didengar. Tekan **Dengar** untuk mendengar teks, **Periksa** untuk menilai, lalu **Lanjut** setelah membaca penjelasan.
  4. Di akhir level muncul bintang (1 bila ada yang benar, 2 bila benar minimal 60%, 3 bila minimal 90%) dan pilihan Ulangi level atau Level berikutnya.
  5. Progres (skor dan bintang) tersimpan otomatis di `%AppData%\Phrasia\progress.json`; hapus berkas itu untuk memulai dari awal. Aplikasi tidak memakai jaringan, akun, atau iklan dan tidak menyimpan data pribadi.
  6. Tombol Dengar memerlukan suara bahasa Inggris pada Windows (biasanya sudah terpasang). Bila tidak ada, tombol Dengar tidak mengeluarkan suara dan soal tetap dapat dikerjakan.

## Rancangan

Solusi terdiri dari dua proyek. **Logika** (class library) berisi soal, level, penilaian, skor, bintang, sesi belajar, dan kontrak penyimpanan serta suara; proyek ini tidak merujuk System.Windows.Forms. **Aplikasi** (Windows Forms) hanya menampilkan layar (`FormUtama`, `LearnForm`, `ResultForm`), menyusun objek di `Program.cs`, dan berisi `SystemSpeechService`. Diagram di bawah menggambarkan kode terakhir.

```mermaid
classDiagram
    direction TB

    class Question {
        <<abstract>>
        +string Prompt
        +string Explanation
        +int Points
        #Question(prompt, explanation, points)
        +Evaluate(answer)* bool
        +BuildFeedback(isCorrect) string
        +ToString() string
    }

    class ArrangeSentenceQuestion {
        +IReadOnlyList~string~ Phrases
        +string CorrectSentence
        +Evaluate(answer) bool
        +BuildFeedback(isCorrect) string
    }

    class CompleteSentenceQuestion {
        +IReadOnlyList~string~ Choices
        +int CorrectIndex
        +string CorrectAnswer
        +Evaluate(answer) bool
        +BuildFeedback(isCorrect) string
    }

    class VocabularyQuestion {
        +string Word
        +string SpeechText
        +Evaluate(answer) bool
        +BuildFeedback(isCorrect) string
    }

    class Level {
        +double PassRatio$
        +string Title
        +int Number
        +IReadOnlyList~Question~ Questions
        +Level(title)
        +Level(title, number)
        +AddQuestion(q) void
        +IsCompleted(correctCount) bool
    }

    class UserProgress {
        +int MaxLevels$
        +int TotalScore
        +IReadOnlyDictionary~int,int~ StarsByLevel
        +int CompletedLevelCount
        +AddScore(points) void
        +SetStars(level, stars) void
        +GetStars(level) int
        +IsLevelCompleted(level) bool
        +IsLevelUnlocked(level) bool
        +Restore(score, stars)$ UserProgress
    }

    class GameSession {
        <<IDisposable>>
        +Level Level
        +UserProgress Progress
        +int CorrectCount
        +bool ProgressWasReset
        +bool IsFinished
        +Question CurrentQuestion
        +event AnswerEvaluated
        +event LevelCompleted
        +GameSession(level, progress, store, tts)
        +Start(level, store, tts)$ GameSession
        +Submit(answer) bool
        +Speak(text) void
        +CalculateStars(correct, total)$ int
        +Dispose() void
    }

    class IProgressStore {
        <<interface>>
        +Load() UserProgress
        +Save(progress) void
    }

    class JsonProgressStore {
        +Load() UserProgress
        +Save(progress) void
    }

    class InMemoryProgressStore {
        +Load() UserProgress
        +Save(progress) void
    }

    class ITextToSpeech {
        <<interface>>
        +bool IsAvailable
        +Speak(text) void
    }

    class SilentSpeechService {
        +bool IsAvailable
        +Speak(text) void
    }

    class SystemSpeechService {
        <<Aplikasi, IDisposable>>
        +bool IsAvailable
        +Speak(text) void
        +Dispose() void
    }

    class InvalidAnswerException
    class ProgressFileCorruptException

    class AnswerEvaluatedEventArgs {
        +Question Question
        +bool IsCorrect
        +string Feedback
        +int PointsEarned
    }

    class LevelCompletedEventArgs {
        +int CorrectCount
        +int TotalQuestions
        +int Stars
    }

    class FormUtama {
        <<Aplikasi, WinForms>>
    }
    class LearnForm {
        <<Aplikasi, WinForms>>
    }
    class ResultForm {
        <<Aplikasi, WinForms>>
    }

    Question <|-- ArrangeSentenceQuestion
    Question <|-- CompleteSentenceQuestion
    Question <|-- VocabularyQuestion
    Exception <|-- InvalidAnswerException
    Exception <|-- ProgressFileCorruptException
    EventArgs <|-- AnswerEvaluatedEventArgs
    EventArgs <|-- LevelCompletedEventArgs

    Level *-- Question
    GameSession o-- Level
    GameSession o-- UserProgress

    IProgressStore <|.. JsonProgressStore
    IProgressStore <|.. InMemoryProgressStore
    ITextToSpeech <|.. SystemSpeechService
    ITextToSpeech <|.. SilentSpeechService

    GameSession ..> IProgressStore : DI konstruktor
    GameSession ..> ITextToSpeech : DI konstruktor
    GameSession ..> InvalidAnswerException : melempar
    GameSession ..> ProgressFileCorruptException : menangkap
    JsonProgressStore ..> ProgressFileCorruptException : melempar
    GameSession ..> AnswerEvaluatedEventArgs : memicu event
    GameSession ..> LevelCompletedEventArgs : memicu event

    FormUtama ..> GameSession : membuat (using)
    FormUtama ..> LearnForm
    FormUtama ..> ResultForm
    LearnForm ..> GameSession : berlangganan event
```

Alur satu soal: siswa menjawab di `LearnForm`, form memanggil `GameSession.Submit()`, sesi menilai lewat `Question.Evaluate()`, lalu memicu event `AnswerEvaluated`. `LearnForm` memperbarui umpan balik dan skor. Saat level selesai, `GameSession` menghitung bintang dan memicu `LevelCompleted`; hasilnya ditangkap `LearnForm` dan diteruskan `FormUtama` ke `ResultForm`. Progres disimpan lewat `IProgressStore` saat sesi di-`Dispose()`.

**Polimorfisme dan Template Method pada soal**   
`Question` adalah abstract class dengan `Evaluate()` (abstract) dan `BuildFeedback()` (virtual). Tiga jenis soal (`ArrangeSentenceQuestion`, `CompleteSentenceQuestion`, `VocabularyQuestion`) mengisi aturan penilaiannya sendiri. `GameSession` menilai semua soal lewat satu pemanggilan tanpa mengecek tipe, sehingga jenis soal baru bisa ditambah tanpa mengubah kelas lain.

**Strategy untuk penyimpanan dan suara**  
`IProgressStore` (`JsonProgressStore`, `InMemoryProgressStore`) dan `ITextToSpeech` (`SystemSpeechService`, `SilentSpeechService`) adalah cara kerja yang dapat ditukar. Keduanya disuntikkan ke `GameSession` lewat konstruktor (Dependency Injection), jadi logika tidak terikat ke berkas atau suara Windows.

**Null Object**  
`SilentSpeechService` dipakai saat suara bahasa Inggris tidak tersedia di komputer. Aplikasi tetap berjalan tanpa perlu `if` pengecekan di setiap pemanggilan `Speak()`.

**Observer lewat event C#**  
`GameSession` mengumumkan `AnswerEvaluated` dan `LevelCompleted`, sementara form berlangganan. Logika tidak perlu tahu form mana yang mendengarkan.

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | sebagian | Ada: ide dan 30 soal (3 level), umpan balik edukatif, bintang, progres JSON, petunjuk di layar awal, tanpa jaringan, akun, dan iklan, serta cara membuat paket rilis. Uji coba pengguna dan validasi guru dicatat di Laporan Akhir. |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | selesai | Question dan tiga turunannya, Level, UserProgress, GameSession, IProgressStore, ITextToSpeech, InvalidAnswerException, ProgressFileCorruptException; GameSession dipakai dengan using di FormUtama.PlayLevel. |
| K6 | Event | selesai | AnswerEvaluated dan LevelCompleted di GameSession; LearnForm berlangganan dengan += |
| K7 | Logika murni | sebagian | Proyek Logika tidak merujuk System.Windows.Forms atau kelas gambar, dan suara lewat ITextToSpeech. JsonProgressStore (memakai System.IO) masih berada di proyek Logika. |

## Yang belum selesai

- Judul Level 3 di `FormUtama` (`LevelTitles`) masih "Present Perfect", padahal isinya Future tense.
- Level terkunci belum diterapkan: `UserProgress.IsLevelUnlocked` selalu `true`.
- `Level.PassRatio` dan `Level.IsCompleted` belum dipakai oleh `GameSession.CalculateStars`, jadi satu jawaban benar sudah memberi 1 bintang.
- Soal dikte baru 6 dari 30 soal; target 20 kosa kata belum tercapai.
- Level Present Perfect (tense keempat pada proposal) belum ada.
- Fitur mengulang hanya soal yang salah belum ada (yang tersedia: Ulangi level).
- `JsonProgressStore` belum dipindah ke proyek Aplikasi (K7), dan sisa kerangka (`IPenyimpanan`, `PenyimpananMemori`, `PenyimpananBerkas`, `Contoh/Penghitung`) belum dihapus.
