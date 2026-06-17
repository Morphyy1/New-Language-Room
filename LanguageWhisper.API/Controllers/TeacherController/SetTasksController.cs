using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.TeacherController;

public class SetTasksController : Controller
{
    private readonly TaskService _taskService;
    private readonly ClassService _classService;
    private readonly StudentService _studentService;

    public SetTasksController(TaskService taskService, ClassService classService, StudentService studentService)
    {
        _taskService = taskService;
        _classService = classService;
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<IActionResult> SetTasksView(int classId)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("TeacherId")))
            return RedirectToAction("Sing", "SingView");

        var tasks = await _taskService.GetAllTasksAsync();
        ViewBag.Tasks = tasks;
        ViewBag.ClassId = classId;

        var cls = await _classService.GetClassByIdAsync(classId);
        ViewBag.ClassName = cls?.ClassName ?? "";

        var students = await _studentService.GetStudentsByClassIdAsync(classId);
        ViewBag.StudentCount = students.Count;
        ViewBag.TeacherName = HttpContext.Session.GetString("TeacherName") ?? "Преподаватель";

        return View("~/Views/TeacherViews/SetTasksView.cshtml");
    }

    [HttpPost]
    public async Task<IActionResult> AssignSelectedTasks(string taskIds, int classId)
    {
        if (string.IsNullOrWhiteSpace(taskIds))
        {
            TempData["Error"] = "Выберите хотя бы одно задание";
            return RedirectToAction("SetTasksView", new { classId });
        }

        var idList = taskIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToList();

        foreach (var taskId in idList)
        {
            await _taskService.AssignTaskToClassAsync(classId, new AssignTaskDto
            {
                TaskId = taskId
            });
        }

        TempData["Success"] = $"Назначено {idList.Count} заданий классу";
        return RedirectToAction("Classes", "Classes");
    }
}