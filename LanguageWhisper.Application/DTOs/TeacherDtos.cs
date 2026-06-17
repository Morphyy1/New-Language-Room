namespace LanguageWhisper.Application.DTOs;

public class TeacherLoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class TeacherRegisterDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class TeacherDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AccessCode { get; set; } = string.Empty;
    public string? Phone { get; set; }
}

public class TeacherLoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public TeacherDto Teacher { get; set; } = null!;
}
