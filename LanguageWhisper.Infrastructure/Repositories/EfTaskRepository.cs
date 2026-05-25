using Microsoft.EntityFrameworkCore;
using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Interfaces;
using LanguageWhisper.Domain.Entities;
using LanguageWhisper.Infrastructure.Data;

namespace LanguageWhisper.Infrastructure.Repositories;

public class EfTaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public EfTaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskDto>> GetAllTasksAsync()
    {
        var tasks = await _context.Tasks
            .Where(t => t.IsActive)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return tasks.Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            TextToRead = t.TextToRead,
            Description = t.Description,
            ReferenceAudioUrl = t.ReferenceAudioUrl,
            TotalWords = Tokenize(t.TextToRead).Count,
            CreatedAt = t.CreatedAt
        }).ToList();
    }

    public async Task<TaskDto?> GetTaskByIdAsync(int id)
    {
        var t = await _context.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        if (t == null) return null;

        return new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            TextToRead = t.TextToRead,
            Description = t.Description,
            ReferenceAudioUrl = t.ReferenceAudioUrl,
            TotalWords = Tokenize(t.TextToRead).Count,
            CreatedAt = t.CreatedAt
        };
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int teacherId, string? audioUrl = null)
    {
        var entity = new TaskEntity
        {
            Title = dto.Title,
            TextToRead = dto.TextToRead,
            Description = dto.Description,
            ReferenceAudioUrl = audioUrl,
            CreatedBy = teacherId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Tasks.Add(entity);
        await _context.SaveChangesAsync();

        return new TaskDto
        {
            Id = entity.Id,
            Title = entity.Title,
            TextToRead = entity.TextToRead,
            Description = entity.Description,
            ReferenceAudioUrl = entity.ReferenceAudioUrl,
            TotalWords = Tokenize(entity.TextToRead).Count,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<List<StudentTaskDto>> GetStudentTasksAsync(int studentId)
    {
        var studentTasks = await _context.StudentTasks
            .Include(st => st.Task)
            .Include(st => st.TaskAttempts)
                .ThenInclude(ta => ta.WordErrors)
            .Where(st => st.StudentId == studentId)
            .ToListAsync();

        return studentTasks.Select(st =>
        {
            var totalWords = Tokenize(st.Task.TextToRead).Count;
            var lastAttempt = st.TaskAttempts
                .OrderByDescending(a => a.StartTime)
                .FirstOrDefault();
            var completedWords = lastAttempt != null
                ? totalWords - lastAttempt.WordErrors.Count
                : 0;

            return new StudentTaskDto
            {
                StudentTaskId = st.Id,
                TaskId = st.TaskId,
                Title = st.Task.Title,
                TextToRead = st.Task.TextToRead,
                Description = st.Task.Description,
                ReferenceAudioUrl = st.Task.ReferenceAudioUrl,
                Status = st.Status,
                TotalWords = totalWords,
                CompletedWords = completedWords,
                OverallScore = st.OverallScore,
                CompletedAt = st.CompletedAt,
                AttemptCount = st.TaskAttempts.Count
            };
        }).ToList();
    }

    public async Task<StudentTaskDto?> GetStudentTaskByIdAsync(int studentTaskId)
    {
        var st = await _context.StudentTasks
            .Include(x => x.Task)
            .Include(x => x.TaskAttempts)
                .ThenInclude(ta => ta.WordErrors)
            .FirstOrDefaultAsync(x => x.Id == studentTaskId);

        if (st == null) return null;

        var totalWords = Tokenize(st.Task.TextToRead).Count;
        var lastAttempt = st.TaskAttempts
            .OrderByDescending(a => a.StartTime)
            .FirstOrDefault();
        var completedWords = lastAttempt != null
            ? totalWords - lastAttempt.WordErrors.Count
            : 0;

        return new StudentTaskDto
        {
            StudentTaskId = st.Id,
            TaskId = st.TaskId,
            Title = st.Task.Title,
            TextToRead = st.Task.TextToRead,
            Description = st.Task.Description,
            Status = st.Status,
            TotalWords = totalWords,
            CompletedWords = completedWords,
            OverallScore = st.OverallScore,
            CompletedAt = st.CompletedAt,
            AttemptCount = st.TaskAttempts.Count
        };
    }

    public async Task<List<StudentTaskDetailDto>> GetStudentTaskDetailsAsync(int studentId)
    {
        var studentTasks = await _context.StudentTasks
            .Include(st => st.Task)
            .Include(st => st.TaskAttempts)
                .ThenInclude(ta => ta.WordErrors)
            .Where(st => st.StudentId == studentId)
            .ToListAsync();

        return studentTasks.Select(st =>
        {
            var totalWords = Tokenize(st.Task.TextToRead).Count;
            var lastAttempt = st.TaskAttempts
                .OrderByDescending(a => a.StartTime)
                .FirstOrDefault();
            var completedWords = lastAttempt != null
                ? totalWords - lastAttempt.WordErrors.Count
                : 0;

            return new StudentTaskDetailDto
            {
                StudentTaskId = st.Id,
                TaskId = st.TaskId,
                Title = st.Task.Title,
                TextToRead = st.Task.TextToRead,
                ReferenceAudioUrl = st.Task.ReferenceAudioUrl,
                Status = st.Status,
                TotalWords = totalWords,
                CompletedWords = completedWords,
                OverallScore = st.OverallScore,
                AttemptCount = st.TaskAttempts.Count,
                StudentAudioUrl = lastAttempt?.StudentAudioUrl,
                TranscribedText = lastAttempt?.TranscribedText,
                Errors = lastAttempt?.WordErrors.Select(e => new WordErrorDto
                {
                    WordPosition = e.WordPosition,
                    ExpectedWord = e.ExpectedWord,
                    RecognizedWord = e.RecognizedWord,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    ErrorMessage = e.ErrorMessage
                }).ToList()
            };
        }).ToList();
    }

    public async Task AssignTaskToClassAsync(int classId, AssignTaskDto dto)
    {
        var students = await _context.Students.Where(s => s.ClassId == classId).ToListAsync();
        var taskExists = await _context.Tasks.AnyAsync(t => t.Id == dto.TaskId);

        if (!taskExists) throw new InvalidOperationException("Task not found");

        foreach (var student in students)
        {
            var alreadyAssigned = await _context.StudentTasks.AnyAsync(st =>
                st.StudentId == student.Id && st.TaskId == dto.TaskId);

            if (!alreadyAssigned)
            {
                _context.StudentTasks.Add(new StudentTask
                {
                    StudentId = student.Id,
                    TaskId = dto.TaskId,
                    Status = "Assigned",
                    AssignedAt = DateTime.UtcNow
                });
            }
        }

        var classTaskExists = await _context.ClassTasks.AnyAsync(ct =>
            ct.ClassId == classId && ct.TaskId == dto.TaskId);

        if (!classTaskExists)
        {
            _context.ClassTasks.Add(new ClassTask
            {
                ClassId = classId,
                TaskId = dto.TaskId,
                AssignedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task<SubmissionResultDto> SubmitAttemptAsync(int studentTaskId, string transcribedText, List<WordErrorDto> errors, string? studentAudioUrl = null)
    {
        var studentTask = await _context.StudentTasks
            .Include(st => st.Task)
            .Include(st => st.TaskAttempts)
            .FirstOrDefaultAsync(s => s.Id == studentTaskId);

        if (studentTask == null)
            throw new InvalidOperationException("Student task not found");

        var totalWords = Tokenize(studentTask.Task.TextToRead).Count;
        var correctWords = totalWords - errors.Count;
        var accuracy = totalWords > 0
            ? Math.Round((decimal)correctWords / totalWords * 100, 2)
            : 0;

        var attemptNumber = studentTask.TaskAttempts.Count + 1;

        var attempt = new TaskAttempt
        {
            StudentTaskId = studentTaskId,
            AttemptNumber = attemptNumber,
            TranscribedText = transcribedText,
            StudentAudioUrl = studentAudioUrl,
            StartTime = DateTime.UtcNow,
            DurationSeconds = 0
        };

        _context.TaskAttempts.Add(attempt);
        await _context.SaveChangesAsync();

        foreach (var error in errors)
        {
            _context.WordErrors.Add(new WordError
            {
                TaskAttemptId = attempt.Id,
                WordPosition = error.WordPosition,
                ExpectedWord = error.ExpectedWord,
                RecognizedWord = error.RecognizedWord,
                StartTime = error.StartTime,
                EndTime = error.EndTime,
                ErrorMessage = error.ErrorMessage
            });
        }

        studentTask.OverallScore = accuracy;
        studentTask.Status = accuracy >= 80 ? "Completed" : "InProgress";

        if (accuracy >= 80)
            studentTask.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new SubmissionResultDto
        {
            AttemptId = attempt.Id,
            Accuracy = accuracy,
            IsPassed = accuracy >= 80,
            Errors = errors,
            TotalWords = totalWords,
            CorrectWords = correctWords
        };
    }

    private static List<string> Tokenize(string text)
    {
        return text.Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.Trim(',', '.', '!', '?', ';', ':', '"', '\'', '(', ')', '-'))
            .Where(w => w.Length > 0)
            .ToList();
    }
}
