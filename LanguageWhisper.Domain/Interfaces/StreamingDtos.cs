namespace LanguageWhisper.Domain.Interfaces;

public class WordTiming
{
    public string Word { get; set; } = string.Empty;
    public float Start { get; set; }
    public float End { get; set; }
    public float Confidence { get; set; }
}

public class ChunkAlignmentResult
{
    public List<WordTiming> RecognizedWords { get; set; } = [];
    public int CurrentWordIndex { get; set; }
    public string? CurrentWord { get; set; }
    public List<WordErrorResult> Errors { get; set; } = [];
    public double ProgressPercent { get; set; }
    public double Confidence { get; set; }
    public long Timestamp { get; set; }
}

public class ChunkTranscriptionResult
{
    public string Text { get; set; } = string.Empty;
    public List<WordTiming> Words { get; set; } = [];
    public string Language { get; set; } = "en";
}
