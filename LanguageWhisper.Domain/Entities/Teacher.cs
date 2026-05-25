namespace LanguageWhisper.Domain.Entities;

public class Teacher
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string FullName { get; set; } = string.Empty;
    public string AccessCode { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Class> Classes { get; set; } = new List<Class>();
    public ICollection<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();
}
