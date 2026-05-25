namespace LanguageWhisper.Domain.Entities;

public class TaskAttempt
{
    public int Id { get; set; }
    public int StudentTaskId { get; set; }
    public StudentTask StudentTask { get; set; } = null!;
    public int AttemptNumber { get; set; }
    public string? StudentAudioUrl { get; set; }
    public byte[]? StudentAudioData { get; set; }
    public string? TranscribedText { get; set; }
    public string? WhisperResponseJson { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int? DurationSeconds { get; set; }

    public ICollection<WordError> WordErrors { get; set; } = new List<WordError>();
}
