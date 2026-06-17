namespace LanguageWhisper.Domain.Interfaces;

public class WhisperWordSegment
{
    public string Word { get; set; } = string.Empty;
    public float Start { get; set; }
    public float End { get; set; }
    public float Confidence { get; set; }
}

public class WhisperSegment
{
    public int Id { get; set; }
    public float Start { get; set; }
    public float End { get; set; }
    public string Text { get; set; } = string.Empty;
    public int[] Tokens { get; set; } = [];
}

public class WhisperResponse
{
    public string Text { get; set; } = string.Empty;
    public List<WhisperWordSegment> Words { get; set; } = [];
    public List<WhisperSegment> Segments { get; set; } = [];
}

public interface IWhisperService
{
    Task<WhisperResponse> TranscribeAsync(Stream audioStream, string language = "en");
}
