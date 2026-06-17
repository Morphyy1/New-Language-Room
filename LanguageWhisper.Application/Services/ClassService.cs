using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Interfaces;

namespace LanguageWhisper.Application.Services;

public class ClassService
{
    private readonly IClassRepository _repository;

    public ClassService(IClassRepository repository)
    {
        _repository = repository;
    }

    public Task<List<ClassDto>> GetAllClassesAsync(int teacherId)
        => _repository.GetAllClassesAsync(teacherId);

    public Task<ClassDto?> GetClassByIdAsync(int id)
        => _repository.GetClassByIdAsync(id);

    public Task<ClassDto> CreateClassAsync(CreateClassDto dto, int teacherId)
        => _repository.CreateClassAsync(dto, teacherId);
}