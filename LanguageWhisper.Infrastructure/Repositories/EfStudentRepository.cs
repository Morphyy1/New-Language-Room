using Microsoft.EntityFrameworkCore;
using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Interfaces;
using LanguageWhisper.Domain.Entities;
using LanguageWhisper.Infrastructure.Data;

namespace LanguageWhisper.Infrastructure.Repositories;

public class EfStudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public EfStudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<StudentLoginResponseDto?> LoginByCodeAsync(string accessCode)
    {
        var student = await _context.Students
            .Include(s => s.Class)
            .FirstOrDefaultAsync(s =>
                s.AccessCode.Equals(accessCode) && s.IsActive);

        if (student == null) return null;

        return new StudentLoginResponseDto
        {
            Token = $"student-token-{student.Id}",
            Student = new StudentDto
            {
                Id = student.Id,
                FullName = student.FullName,
                AccessCode = student.AccessCode,
                ClassId = student.ClassId,
                ClassName = student.Class?.ClassName ?? ""
            }
        };
    }

    public async Task<List<StudentListItemDto>> GetStudentsByClassIdAsync(int classId)
    {
        return await _context.Students
            .Where(s => s.ClassId == classId && s.IsActive)
            .Select(s => new StudentListItemDto
            {
                Id = s.Id,
                FullName = s.FullName,
                AccessCode = s.AccessCode,
                CreatedAt = s.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<StudentDto?> GetStudentByIdAsync(int studentId)
    {
        var student = await _context.Students
            .Include(s => s.Class)
            .FirstOrDefaultAsync(s => s.Id == studentId && s.IsActive);

        if (student == null) return null;

        return new StudentDto
        {
            Id = student.Id,
            FullName = student.FullName,
            AccessCode = student.AccessCode,
            ClassId = student.ClassId,
            ClassName = student.Class?.ClassName ?? ""
        };
    }

    public async Task<StudentDto> CreateStudentAsync(int classId, CreateStudentDto dto, string className)
    {
        var random = new Random();
        var code = $"#{random.Next(1000, 9999)}";

        var user = new Domain.Entities.User
        {
            Email = $"student_{Guid.NewGuid():N}@school.com",
            PasswordHash = Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes("student123"))),
            Role = "Student",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var student = new Student
        {
            User = user,
            FullName = dto.FullName,
            AccessCode = code,
            ClassId = classId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return new StudentDto
        {
            Id = student.Id,
            FullName = student.FullName,
            AccessCode = student.AccessCode,
            ClassId = student.ClassId,
            ClassName = className
        };
    }
}