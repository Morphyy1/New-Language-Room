using LanguageWhisper.Application.DTOs;

namespace LanguageWhisper.Application.Interfaces;

public interface ITeacherRepository
{
    Task<TeacherLoginResponseDto?> LoginByCodeAsync(string accessCode);
    Task<TeacherLoginResponseDto?> LoginAsync(TeacherLoginDto dto);
    Task<TeacherDto> RegisterAsync(TeacherRegisterDto dto);
}