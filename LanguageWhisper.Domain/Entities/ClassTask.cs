namespace LanguageWhisper.Domain.Entities;

public class ClassTask
{
    public int Id { get; set; }
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public int TaskId { get; set; }
    public TaskEntity Task { get; set; } = null!;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }
    public bool IsActive { get; set; } = true;
}
