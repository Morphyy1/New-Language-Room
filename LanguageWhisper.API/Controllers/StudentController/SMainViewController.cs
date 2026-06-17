using LanguageWhisper.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.StudentController;

public class SMainViewController : Controller
{
    private readonly TaskService _taskService;

    public SMainViewController(TaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> Main()
    {
        var studentId = HttpContext.Session.GetString("StudentId");
        if (string.IsNullOrEmpty(studentId))
            return RedirectToAction("Sing", "SingView");

        ViewBag.StudentId = studentId;
        ViewBag.StudentName = HttpContext.Session.GetString("StudentName") ?? "Ученик";
        ViewBag.AccessCode = HttpContext.Session.GetString("AccessCode") ?? "";
        ViewBag.ClassName = HttpContext.Session.GetString("ClassName") ?? "";

        var tasks = await _taskService.GetStudentTasksAsync(int.Parse(studentId));
        ViewBag.Tasks = tasks;

        return View("~/Views/StudentViews/MainView.cshtml");
    }

    [HttpPost]
    public IActionResult LogOut()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Sing", "SingView");
    }
}
