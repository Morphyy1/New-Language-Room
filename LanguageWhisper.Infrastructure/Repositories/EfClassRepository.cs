using Microsoft.EntityFrameworkCore;
using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Interfaces;
using LanguageWhisper.Infrastructure.Data;

namespace LanguageWhisper.Infrastructure.Repositories;

public class EfClassRepository : IClassRepository
{
    private readonly AppDbContext _context;

    public EfClassRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClassDto>> GetAllClassesAsync(int teacherId)
    {
        return await _context.Classes
            .Where(c => c.TeacherId == teacherId && c.IsActive)
            .Select(c => new ClassDto
            {
                Id = c.Id,
                ClassName = c.ClassName,
                Description = c.Description,
                StudentCount = c.Students.Count(s => s.IsActive),
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<ClassDto?> GetClassByIdAsync(int id)
    {
        return await _context.Classes
            .Where(c => c.Id == id && c.IsActive)
            .Select(c => new ClassDto
            {
                Id = c.Id,
                ClassName = c.ClassName,
                Description = c.Description,
                StudentCount = c.Students.Count(s => s.IsActive),
                CreatedAt = c.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ClassDto> CreateClassAsync(CreateClassDto dto, int teacherId)
    {
        var entity = new Domain.Entities.Class
        {
            ClassName = dto.ClassName,
            Description = dto.Description,
            TeacherId = teacherId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Classes.Add(entity);
        await _context.SaveChangesAsync();

        return new ClassDto
        {
            Id = entity.Id,
            ClassName = entity.ClassName,
            Description = entity.Description,
            StudentCount = 0,
            CreatedAt = entity.CreatedAt
        };
    }
}