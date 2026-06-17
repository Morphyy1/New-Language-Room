using Microsoft.EntityFrameworkCore;
using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Interfaces;
using LanguageWhisper.Infrastructure.Data;

namespace LanguageWhisper.Infrastructure.Repositories;

public class EfTeacherRepository : ITeacherRepository
{
    private readonly AppDbContext _context;

    public EfTeacherRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TeacherLoginResponseDto?> LoginByCodeAsync(string accessCode)
    {
        var teacher = await _context.Teachers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.AccessCode.Equals(accessCode));

        if (teacher == null) return null;

        return new TeacherLoginResponseDto
        {
            Token = $"teacher-token-{teacher.Id}",
            Teacher = new TeacherDto
            {
                Id = teacher.Id,
                FullName = teacher.FullName,
                Email = teacher.User?.Email ?? "",
                AccessCode = teacher.AccessCode,
                Phone = teacher.Phone
            }
        };
    }

    public async Task<TeacherLoginResponseDto?> LoginAsync(TeacherLoginDto dto)
    {
        var teacher = await _context.Teachers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t =>
                t.User != null && t.User.Email == dto.Email);

        if (teacher == null) return null;

        return new TeacherLoginResponseDto
        {
            Token = $"teacher-token-{teacher.Id}",
            Teacher = new TeacherDto
            {
                Id = teacher.Id,
                FullName = teacher.FullName,
                Email = teacher.User?.Email ?? "",
                AccessCode = teacher.AccessCode,
                Phone = teacher.Phone
            }
        };
    }

    public async Task<TeacherDto> RegisterAsync(TeacherRegisterDto dto)
    {
        var user = new Domain.Entities.User
        {
            Email = dto.Email,
            PasswordHash = dto.Password,
            Role = "Teacher",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var random = new Random();
        var teacher = new Domain.Entities.Teacher
        {
            UserId = user.Id,
            FullName = dto.FullName,
            AccessCode = $"#{random.Next(1000, 9999)}",
            Phone = dto.Phone,
            CreatedAt = DateTime.UtcNow
        };

        _context.Teachers.Add(teacher);
        await _context.SaveChangesAsync();

        return new TeacherDto
        {
            Id = teacher.Id,
            FullName = teacher.FullName,
            Email = dto.Email,
            AccessCode = teacher.AccessCode,
            Phone = teacher.Phone
        };
    }
}