namespace LanguageWhisper.Domain.Entities;

public class TaskEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TextToRead { get; set; } = string.Empty;
    public string? ReferenceAudioUrl { get; set; }
    public byte[]? ReferenceAudioData { get; set; }
    public int CreatedBy { get; set; }
    public Teacher CreatedByTeacher { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public ICollection<StudentTask> StudentTasks { get; set; } = new List<StudentTask>();
    public ICollection<ClassTask> ClassTasks { get; set; } = new List<ClassTask>();
}
