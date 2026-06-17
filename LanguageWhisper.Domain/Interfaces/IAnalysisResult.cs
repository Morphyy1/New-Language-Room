namespace LanguageWhisper.Domain.Interfaces;

public class WordErrorResult
{
    public int WordPosition { get; set; }
    public string ExpectedWord { get; set; } = string.Empty;
    public string? RecognizedWord { get; set; }
    public double StartTime { get; set; }
    public double EndTime { get; set; }
    public decimal? Confidence { get; set; }
    public bool IsError { get; set; }
    public string? ErrorMessage { get; set; }
}

public class AnalysisResult
{
    public int TotalWords { get; set; }
    public int CorrectWords { get; set; }
    public decimal Accuracy { get; set; }
    public List<WordErrorResult> Errors { get; set; } = [];
    public bool IsPassed => Accuracy >= 80;
}
