using Microsoft.EntityFrameworkCore;
using LanguageWhisper.Domain.Entities;

namespace LanguageWhisper.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        try
        {
            await context.Database.ExecuteSqlRawAsync(
                "ALTER TABLE \"Teachers\" ADD COLUMN \"AccessCode\" character varying(20) NOT NULL DEFAULT '#0000'");
        }
        catch
        {
        }

        try
        {
            await context.Database.ExecuteSqlRawAsync(
                "CREATE UNIQUE INDEX \"IX_Teachers_AccessCode\" ON \"Teachers\" (\"AccessCode\")");
        }
        catch
        {
        }

        if (await context.Users.AnyAsync())
            return;

        var passwordHash = BCryptHelper.HashPassword("teacher123");

        var teacherUser = new User
        {
            Email = "teacher@school.com",
            PasswordHash = passwordHash,
            Role = "Teacher",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        context.Users.Add(teacherUser);
        await context.SaveChangesAsync();

        var teacher = new Teacher
        {
            UserId = teacherUser.Id,
            FullName = "Мария Ивановна Петрова",
            AccessCode = "#1234",
            CreatedAt = DateTime.UtcNow
        };

        context.Teachers.Add(teacher);
        await context.SaveChangesAsync();

        var class1 = new Domain.Entities.Class
        {
            TeacherId = teacher.Id,
            ClassName = "Английский 3А",
            Description = "3 класс, группа А",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        context.Classes.Add(class1);
        await context.SaveChangesAsync();

        var studentNames = new[]
        {
            "Лавринович Станислав Дмитриевич",
            "Иванов Иван Иванович",
            "Петрова Анна Сергеевна",
            "Сидоров Алексей Петрович",
            "Кузнецова Мария Андреевна",
            "Васильев Дмитрий Николаевич",
            "Смирнова Елена Владимировна",
            "Козлов Артём Михайлович"
        };

        var random = new Random();
        foreach (var name in studentNames)
        {
            var studentUser = new User
            {
                Email = $"student_{Guid.NewGuid():N}@school.com",
                PasswordHash = BCryptHelper.HashPassword("student123"),
                Role = "Student",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            context.Users.Add(studentUser);
            await context.SaveChangesAsync();

            var student = new Student
            {
                UserId = studentUser.Id,
                FullName = name,
                AccessCode = $"#{random.Next(1000, 9999)}",
                ClassId = class1.Id,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            context.Students.Add(student);
        }

        await context.SaveChangesAsync();
    }
}

internal static class BCryptHelper
{
    public static string HashPassword(string password)
    {
        return Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(password)
            )
        );
    }
}
