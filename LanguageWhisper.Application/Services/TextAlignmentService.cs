using LanguageWhisper.Domain.Interfaces;

namespace LanguageWhisper.Application.Services;

public class TextAlignmentService : ITextAlignmentService
{
    public ChunkAlignmentResult AlignChunk(
        string expectedText, ChunkTranscriptionResult chunk, int currentWordIndex, long timestamp)
    {
        var expectedWords = Tokenize(expectedText);
        var recognizedWords = chunk.Words;

        if (recognizedWords.Count == 0)
        {
            return new ChunkAlignmentResult
            {
                RecognizedWords = [],
                CurrentWordIndex = currentWordIndex,
                CurrentWord = currentWordIndex < expectedWords.Count ? expectedWords[currentWordIndex] : null,
                Errors = [],
                ProgressPercent = expectedWords.Count > 0
                    ? (double)(currentWordIndex + 1) / expectedWords.Count * 100
                    : 0,
                Confidence = 0,
                Timestamp = timestamp
            };
        }

        var errors = new List<WordErrorResult>();
        int matchedIndex = currentWordIndex;

        for (int i = 0; i < recognizedWords.Count; i++)
        {
            var recognized = recognizedWords[i].Word.ToLower().Trim();
            int bestPos = FindBestMatch(expectedWords, recognized, matchedIndex);

            if (bestPos >= 0 && bestPos >= matchedIndex)
            {
                for (int gap = matchedIndex; gap < bestPos; gap++)
                {
                    errors.Add(new WordErrorResult
                    {
                        WordPosition = gap,
                        ExpectedWord = expectedWords[gap],
                        RecognizedWord = null,
                        StartTime = 0,
                        EndTime = 0,
                        Confidence = 0,
                        IsError = true,
                        ErrorMessage = $"Пропущено слово \"{expectedWords[gap]}\""
                    });
                }
                matchedIndex = bestPos + 1;
            }
            else
            {
                var expected = bestPos >= 0 && bestPos < expectedWords.Count
                    ? expectedWords[bestPos]
                    : "?";

                errors.Add(new WordErrorResult
                {
                    WordPosition = bestPos >= 0 ? bestPos : matchedIndex,
                    ExpectedWord = expected,
                    RecognizedWord = recognizedWords[i].Word,
                    StartTime = recognizedWords[i].Start,
                    EndTime = recognizedWords[i].End,
                    Confidence = (decimal)recognizedWords[i].Confidence,
                    IsError = true,
                    ErrorMessage = GenerateErrorMessage(expected, recognized)
                });

                if (bestPos >= 0 && bestPos >= matchedIndex)
                    matchedIndex = bestPos + 1;
            }
        }

        var currentWord = matchedIndex < expectedWords.Count ? expectedWords[matchedIndex] : null;
        var progressPercent = expectedWords.Count > 0
            ? (double)matchedIndex / expectedWords.Count * 100
            : 0;

        var avgConfidence = recognizedWords.Any()
            ? recognizedWords.Average(w => w.Confidence)
            : 0;

        return new ChunkAlignmentResult
        {
            RecognizedWords = recognizedWords,
            CurrentWordIndex = matchedIndex,
            CurrentWord = currentWord,
            Errors = errors,
            ProgressPercent = Math.Min(progressPercent, 100),
            Confidence = avgConfidence,
            Timestamp = timestamp
        };
    }

    public AnalysisResult AlignComplete(string expectedText, WhisperResponse transcription)
    {
        var expectedWords = Tokenize(expectedText);
        var recognizedWords = transcription.Words;

        var errors = new List<WordErrorResult>();
        int correctCount = 0;

        for (int i = 0; i < expectedWords.Count; i++)
        {
            var expected = expectedWords[i].ToLower().Trim();
            string? recognized = null;

            if (i < recognizedWords.Count)
            {
                recognized = recognizedWords[i]?.Word?.ToLower().Trim();
            }

            var isMatch = !string.IsNullOrEmpty(recognized) && expected == recognized;

            if (isMatch)
            {
                correctCount++;
            }
            else
            {
                errors.Add(new WordErrorResult
                {
                    WordPosition = i,
                    ExpectedWord = expectedWords[i],
                    RecognizedWord = recognized,
                    StartTime = i < recognizedWords.Count ? recognizedWords[i].Start : 0,
                    EndTime = i < recognizedWords.Count ? recognizedWords[i].End : 0,
                    Confidence = i < recognizedWords.Count ? (decimal)recognizedWords[i].Confidence : 0,
                    IsError = true,
                    ErrorMessage = GenerateErrorMessage(expected, recognized)
                });
            }
        }

        var accuracy = expectedWords.Count > 0
            ? (decimal)correctCount / expectedWords.Count * 100
            : 0;

        return new AnalysisResult
        {
            TotalWords = expectedWords.Count,
            CorrectWords = correctCount,
            Accuracy = Math.Round(accuracy, 2),
            Errors = errors
        };
    }

    private static List<string> Tokenize(string text)
    {
        return text.Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.Trim(',', '.', '!', '?', ';', ':', '"', '\'', '(', ')', '-'))
            .Where(w => w.Length > 0)
            .ToList();
    }

    private static int FindBestMatch(List<string> expectedWords, string word, int startIndex)
    {
        var normalizedWord = word.ToLower().Trim();

        for (int i = startIndex; i < expectedWords.Count; i++)
        {
            if (expectedWords[i].ToLower().Trim() == normalizedWord)
            {
                return i;
            }
        }

        for (int i = startIndex; i < expectedWords.Count; i++)
        {
            if (LevenshteinDistance(expectedWords[i].ToLower().Trim(), normalizedWord) <= 2)
            {
                return i;
            }
        }

        return -1;
    }

    private static string GenerateErrorMessage(string? expected, string? recognized)
    {
        if (string.IsNullOrEmpty(recognized))
            return "Слово пропущено";

        var distance = LevenshteinDistance(expected ?? "", recognized);
        if (distance <= 2)
            return $"Похоже на '{expected}', но произнесите четче";

        return $"Ожидалось '{expected}', распознано '{recognized}'";
    }

    private static int LevenshteinDistance(string s, string t)
    {
        var n = s.Length;
        var m = t.Length;
        var d = new int[n + 1, m + 1];

        if (n == 0) return m;
        if (m == 0) return n;

        for (int i = 0; i <= n; i++) d[i, 0] = i;
        for (int j = 0; j <= m; j++) d[0, j] = j;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= m; j++)
            {
                var cost = s[i - 1] == t[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(
                    Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost
                );
            }
        }

        return d[n, m];
    }
}
