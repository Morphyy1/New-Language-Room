namespace LanguageWhisper.Domain.Entities;

public class WordError
{
    public int Id { get; set; }
    public int TaskAttemptId { get; set; }
    public TaskAttempt TaskAttempt { get; set; } = null!;
    public int WordPosition { get; set; }
    public string ExpectedWord { get; set; } = string.Empty;
    public string? RecognizedWord { get; set; }
    public double StartTime { get; set; }
    public double EndTime { get; set; }
    public decimal? Confidence { get; set; }
    public bool IsError { get; set; }
    public string? ErrorMessage { get; set; }
}
