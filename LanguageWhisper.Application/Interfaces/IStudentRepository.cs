using LanguageWhisper.Application.DTOs;

namespace LanguageWhisper.Application.Interfaces;

public interface IStudentRepository
{
    Task<StudentLoginResponseDto?> LoginByCodeAsync(string accessCode);
    Task<List<StudentListItemDto>> GetStudentsByClassIdAsync(int classId);
    Task<StudentDto?> GetStudentByIdAsync(int studentId);
    Task<StudentDto> CreateStudentAsync(int classId, CreateStudentDto dto, string className);
}