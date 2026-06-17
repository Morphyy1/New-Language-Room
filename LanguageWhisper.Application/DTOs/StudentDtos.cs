namespace LanguageWhisper.Application.DTOs;

public class StudentLoginDto
{
    public string AccessCode { get; set; } = string.Empty;
}

public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string AccessCode { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
}

public class StudentLoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public StudentDto Student { get; set; } = null!;
}

public class CreateStudentDto
{
    public string FullName { get; set; } = string.Empty;
}

public class StudentListItemDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string AccessCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
