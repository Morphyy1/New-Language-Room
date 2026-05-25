using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Interfaces;

namespace LanguageWhisper.Application.Services;

public class TeacherService
{
    private readonly ITeacherRepository _repository;

    public TeacherService(ITeacherRepository repository)
    {
        _repository = repository;
    }

    public Task<TeacherLoginResponseDto?> LoginByCodeAsync(string accessCode)
        => _repository.LoginByCodeAsync(accessCode);

    public Task<TeacherLoginResponseDto?> LoginAsync(TeacherLoginDto dto)
        => _repository.LoginAsync(dto);

    public Task<TeacherDto> RegisterAsync(TeacherRegisterDto dto)
        => _repository.RegisterAsync(dto);
}