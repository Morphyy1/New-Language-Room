namespace LanguageWhisper.Domain.Entities;

public class StudentTask
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int TaskId { get; set; }
    public TaskEntity Task { get; set; } = null!;
    public string Status { get; set; } = "Assigned";
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal? OverallScore { get; set; }

    public ICollection<TaskAttempt> TaskAttempts { get; set; } = new List<TaskAttempt>();
}
