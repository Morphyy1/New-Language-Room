namespace LanguageWhisper.Application.DTOs;

public class CreateClassDto
{
    public string ClassName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class ClassDto
{
    public int Id { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int StudentCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
