using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Interfaces;

namespace LanguageWhisper.Application.Services;

public class TaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public Task<List<TaskDto>> GetAllTasksAsync() => _repository.GetAllTasksAsync();
    public Task<TaskDto?> GetTaskByIdAsync(int id) => _repository.GetTaskByIdAsync(id);
    public Task<TaskDto> CreateTaskAsync(CreateTaskDto dto, int teacherId, string? audioUrl = null)
        => _repository.CreateTaskAsync(dto, teacherId, audioUrl);
    public Task<List<StudentTaskDto>> GetStudentTasksAsync(int studentId) => _repository.GetStudentTasksAsync(studentId);
    public Task<StudentTaskDto?> GetStudentTaskByIdAsync(int studentTaskId) => _repository.GetStudentTaskByIdAsync(studentTaskId);
    public Task<List<StudentTaskDetailDto>> GetStudentTaskDetailsAsync(int studentId) => _repository.GetStudentTaskDetailsAsync(studentId);
    public Task AssignTaskToClassAsync(int classId, AssignTaskDto dto) => _repository.AssignTaskToClassAsync(classId, dto);
    public Task<SubmissionResultDto> SubmitAttemptAsync(int studentTaskId, string transcribedText, List<WordErrorDto> errors, string? studentAudioUrl = null)
        => _repository.SubmitAttemptAsync(studentTaskId, transcribedText, errors, studentAudioUrl);
}
