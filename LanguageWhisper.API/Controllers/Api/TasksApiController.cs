using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Services;
using LanguageWhisper.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.Api;

[Route("api/tasks")]
[ApiController]
public class TasksApiController : ControllerBase
{
    private readonly TaskService _taskService;
    private readonly IWhisperService _whisperService;
    private readonly PronunciationAnalyzer _analyzer;
    private readonly IWebHostEnvironment _env;

    public TasksApiController(
        TaskService taskService,
        IWhisperService whisperService,
        PronunciationAnalyzer analyzer,
        IWebHostEnvironment env)
    {
        _taskService = taskService;
        _whisperService = whisperService;
        _analyzer = analyzer;
        _env = env;
    }

    [HttpPost("submit")]
    [RequestSizeLimit(50 * 1024 * 1024)]
    public async Task<IActionResult> SubmitAttempt([FromForm] int studentTaskId, [FromForm] IFormFile audio)
    {
        if (audio == null || audio.Length == 0)
            return BadRequest(new { error = "Аудиофайл не предоставлен" });

        var studentTask = await _taskService.GetStudentTaskByIdAsync(studentTaskId);
        if (studentTask == null)
            return NotFound(new { error = "Задание не найдено" });

        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "audio");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"attempt_{studentTaskId}_{DateTime.UtcNow:yyyyMMddHHmmss}.wav";
        var filePath = Path.Combine(uploadsDir, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await audio.CopyToAsync(stream);
        }

        WhisperResponse whisperResponse;
        await using (var audioStream = audio.OpenReadStream())
        {
            whisperResponse = await _whisperService.TranscribeAsync(audioStream);
        }

        var analysis = _analyzer.Analyze(studentTask.TextToRead, whisperResponse);

        var wordErrors = analysis.Errors.Select(e => new WordErrorDto
        {
            WordPosition = e.WordPosition,
            ExpectedWord = e.ExpectedWord,
            RecognizedWord = e.RecognizedWord,
            StartTime = e.StartTime,
            EndTime = e.EndTime,
            ErrorMessage = e.ErrorMessage
        }).ToList();

        var audioUrl = $"/uploads/audio/{fileName}";
        var result = await _taskService.SubmitAttemptAsync(studentTaskId, whisperResponse.Text, wordErrors, audioUrl);

        return Ok(result);
    }

    [HttpGet("list")]
    public async Task<IActionResult> GetTasks()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        return Ok(tasks);
    }

    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetStudentTasks(int studentId)
    {
        var tasks = await _taskService.GetStudentTasksAsync(studentId);
        return Ok(tasks);
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
    {
        var teacherId = HttpContext.Session.GetString("TeacherId");
        if (string.IsNullOrEmpty(teacherId))
            return Unauthorized(new { error = "Не авторизован" });

        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.TextToRead))
            return BadRequest(new { error = "Заполните обязательные поля" });

        var task = await _taskService.CreateTaskAsync(dto, int.Parse(teacherId));
        return Ok(task);
    }

    [HttpPost("assign")]
    public async Task<IActionResult> AssignTask([FromQuery] int classId, [FromBody] AssignTaskDto dto)
    {
        await _taskService.AssignTaskToClassAsync(classId, dto);
        return Ok(new { message = "Задание назначено" });
    }
}
