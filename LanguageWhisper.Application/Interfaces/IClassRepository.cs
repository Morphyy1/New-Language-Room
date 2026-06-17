using LanguageWhisper.Application.DTOs;

namespace LanguageWhisper.Application.Interfaces;

public interface IClassRepository
{
    Task<List<ClassDto>> GetAllClassesAsync(int teacherId);
    Task<ClassDto?> GetClassByIdAsync(int id);
    Task<ClassDto> CreateClassAsync(CreateClassDto dto, int teacherId);
}