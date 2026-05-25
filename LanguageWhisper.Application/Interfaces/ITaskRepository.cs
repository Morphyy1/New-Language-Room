using LanguageWhisper.Application.DTOs;

namespace LanguageWhisper.Application.Interfaces;

public interface ITaskRepository
{
    Task<List<TaskDto>> GetAllTasksAsync();
    Task<TaskDto?> GetTaskByIdAsync(int id);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int teacherId, string? audioUrl);
    Task<List<StudentTaskDto>> GetStudentTasksAsync(int studentId);
    Task<StudentTaskDto?> GetStudentTaskByIdAsync(int studentTaskId);
    Task<List<StudentTaskDetailDto>> GetStudentTaskDetailsAsync(int studentId);
    Task AssignTaskToClassAsync(int classId, AssignTaskDto dto);
    Task<SubmissionResultDto> SubmitAttemptAsync(int studentTaskId, string transcribedText, List<WordErrorDto> errors, string? studentAudioUrl = null);
}
