using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.TeacherController;

public class TMainViewController : Controller
{
    private readonly TaskService _taskService;
    private readonly ClassService _classService;
    private readonly ILogger<TMainViewController> _logger;

    public TMainViewController(TaskService taskService, ClassService classService, ILogger<TMainViewController> logger)
    {
        _taskService = taskService;
        _classService = classService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Main()
    {
        var teacherId = HttpContext.Session.GetString("TeacherId");
        _logger.LogInformation("TMainView.Main called, TeacherId session: {Id}", teacherId);

        if (string.IsNullOrEmpty(teacherId))
        {
            _logger.LogWarning("No TeacherId in session, redirecting to login");
            return RedirectToAction("Sing", "SingView");
        }

        ViewBag.TeacherId = teacherId;
        ViewBag.TeacherName = HttpContext.Session.GetString("TeacherName") ?? "Преподаватель";
        ViewBag.AccessCode = HttpContext.Session.GetString("AccessCode") ?? "";

        var tasks = await _taskService.GetAllTasksAsync();
        var classes = await _classService.GetAllClassesAsync(int.Parse(teacherId));

        ViewBag.Tasks = tasks;
        ViewBag.Classes = classes;

        _logger.LogInformation("TMainView.Main returning view for teacher");
        return View("~/Views/TeacherViews/MainView.cshtml");
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask(string title, string description, string textToRead, IFormFile? audioFile)
    {
        var teacherId = HttpContext.Session.GetString("TeacherId");
        if (string.IsNullOrEmpty(teacherId))
            return RedirectToAction("Sing", "SingView");

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(textToRead))
        {
            TempData["Error"] = "Заполните обязательные поля";
            return RedirectToAction("Main");
        }

        string? audioUrl = null;

        if (audioFile != null && audioFile.Length > 0)
        {
            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "audio");
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid():N}_{Path.GetFileName(audioFile.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await audioFile.CopyToAsync(stream);
            }

            audioUrl = $"/uploads/audio/{fileName}";
        }

        await _taskService.CreateTaskAsync(new CreateTaskDto
        {
            Title = title,
            Description = description,
            TextToRead = textToRead
        }, int.Parse(teacherId), audioUrl);

        TempData["Success"] = "Задание успешно создано";
        return RedirectToAction("Main");
    }

    [HttpPost]
    public IActionResult LogOut()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Sing", "SingView");
    }
}
