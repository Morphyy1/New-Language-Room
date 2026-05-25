namespace LanguageWhisper.Domain.Entities;

public class Student
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string FullName { get; set; } = string.Empty;
    public string AccessCode { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public ICollection<StudentTask> StudentTasks { get; set; } = new List<StudentTask>();
}
