using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.TeacherController;

public class ClassesController : Controller
{
    private readonly ClassService _classService;
    private readonly StudentService _studentService;
    private readonly TaskService _taskService;

    public ClassesController(ClassService classService, StudentService studentService, TaskService taskService)
    {
        _classService = classService;
        _studentService = studentService;
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> Classes()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("TeacherId")))
            return RedirectToAction("Sing", "SingView");

        var teacherId = int.Parse(HttpContext.Session.GetString("TeacherId")!);
        var classes = await _classService.GetAllClassesAsync(teacherId);
        ViewBag.Classes = classes;
        ViewBag.TeacherName = HttpContext.Session.GetString("TeacherName") ?? "Преподаватель";

        return View("~/Views/TeacherViews/ClassesView.cshtml");
    }

    [HttpPost]
    public async Task<IActionResult> CreateClass(string className, string? description)
    {
        if (string.IsNullOrWhiteSpace(className))
        {
            TempData["Error"] = "Введите название класса";
            return RedirectToAction("Classes");
        }

        var teacherId = int.Parse(HttpContext.Session.GetString("TeacherId")!);
        await _classService.CreateClassAsync(new CreateClassDto
        {
            ClassName = className,
            Description = description
        }, teacherId);

        TempData["Success"] = "Класс успешно создан";
        return RedirectToAction("Classes");
    }

    [HttpPost]
    public async Task<IActionResult> AddStudent(int classId, string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            TempData["Error"] = "Введите ФИО ученика";
            return RedirectToAction("Classes");
        }

        var cls = await _classService.GetClassByIdAsync(classId);
        var className = cls?.ClassName ?? "";

        await _studentService.CreateStudentAsync(classId, new CreateStudentDto
        {
            FullName = fullName
        }, className);

        TempData["Success"] = "Ученик успешно добавлен";
        return RedirectToAction("Classes");
    }

    [HttpGet]
    public async Task<IActionResult> GetStudents(int classId)
    {
        var students = await _studentService.GetStudentsByClassIdAsync(classId);
        return Json(students);
    }

    [HttpGet]
    public async Task<IActionResult> GetStudentDetails(int studentId)
    {
        var student = await _studentService.GetStudentByIdAsync(studentId);
        if (student == null)
            return NotFound();

        var tasks = await _taskService.GetStudentTaskDetailsAsync(studentId);
        var completedTasks = tasks.Count(t => t.Status == "Completed");

        return Json(new
        {
            student.Id,
            student.FullName,
            student.AccessCode,
            TotalTasks = tasks.Count,
            CompletedTasks = completedTasks,
            Tasks = tasks
        });
    }

    [HttpPost]
    public async Task<IActionResult> AssignTask(int classId, int taskId, List<int>? studentIds, DateTime? dueDate)
    {
        await _classService.GetClassByIdAsync(classId);

        await _taskService.AssignTaskToClassAsync(classId, new AssignTaskDto
        {
            TaskId = taskId,
            StudentIds = studentIds,
            DueDate = dueDate
        });

        TempData["Success"] = "Задание назначено";
        return RedirectToAction("Classes");
    }
}