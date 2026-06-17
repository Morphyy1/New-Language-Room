using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Interfaces;

namespace LanguageWhisper.Application.Services;

public class StudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public Task<StudentLoginResponseDto?> LoginByCodeAsync(string accessCode)
        => _repository.LoginByCodeAsync(accessCode);

    public Task<List<StudentListItemDto>> GetStudentsByClassIdAsync(int classId)
        => _repository.GetStudentsByClassIdAsync(classId);

    public Task<StudentDto?> GetStudentByIdAsync(int studentId)
        => _repository.GetStudentByIdAsync(studentId);

    public Task<StudentDto> CreateStudentAsync(int classId, CreateStudentDto dto, string className)
        => _repository.CreateStudentAsync(classId, dto, className);
}