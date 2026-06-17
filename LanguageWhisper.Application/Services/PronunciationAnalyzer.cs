using LanguageWhisper.Domain.Interfaces;

namespace LanguageWhisper.Application.Services;

public class PronunciationAnalyzer
{
    public AnalysisResult Analyze(string expectedText, WhisperResponse whisperResponse)
    {
        var expectedWords = Tokenize(expectedText);
        var recognizedWords = whisperResponse.Words;

        var errors = new List<WordErrorResult>();
        var correctCount = 0;
        var minWordCount = Math.Min(expectedWords.Count, recognizedWords.Count);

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
            .Where(w => !string.IsNullOrWhiteSpace(w))
            .Select(w => w.Trim(',', '.', '!', '?', ';', ':', '"', '\'', '(', ')', '-'))
            .Where(w => w.Length > 0)
            .ToList();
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
