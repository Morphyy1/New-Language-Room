using LanguageWhisper.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.StudentController;

public class SingViewController : Controller
{
    private readonly StudentService _studentService;
    private readonly TeacherService _teacherService;
    private readonly ILogger<SingViewController> _logger;

    public SingViewController(StudentService studentService, TeacherService teacherService, ILogger<SingViewController> logger)
    {
        _studentService = studentService;
        _teacherService = teacherService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Sing()
    {
        return View("~/Views/StudentViews/SingView.cshtml");
    }

    [HttpPost]
    public async Task<IActionResult> Verify(string accessCode)
    {
        _logger.LogInformation("Login attempt with code: {Code}", accessCode);

        if (string.IsNullOrWhiteSpace(accessCode))
        {
            _logger.LogWarning("Empty access code submitted");
            ViewBag.Error = "Введите код доступа";
            return View("~/Views/StudentViews/SingView.cshtml");
        }

        var code = accessCode.Trim();
        _logger.LogInformation("Checking teacher login for code: {Code}", code);

        var teacherResult = await _teacherService.LoginByCodeAsync(code);
        if (teacherResult != null)
        {
            _logger.LogInformation("Teacher found: {Name}, setting session", teacherResult.Teacher.FullName);
            HttpContext.Session.SetString("TeacherId", teacherResult.Teacher.Id.ToString());
            HttpContext.Session.SetString("TeacherName", teacherResult.Teacher.FullName);
            HttpContext.Session.SetString("AccessCode", teacherResult.Teacher.AccessCode);
            HttpContext.Session.SetString("Role", "Teacher");

            _logger.LogInformation("Redirecting to TMainView.Main");
            return RedirectToAction("Main", "TMainView");
        }

        _logger.LogInformation("Checking student login for code: {Code}", code);
        var studentResult = await _studentService.LoginByCodeAsync(code);
        if (studentResult != null)
        {
            _logger.LogInformation("Student found: {Name}, setting session", studentResult.Student.FullName);
            HttpContext.Session.SetString("StudentId", studentResult.Student.Id.ToString());
            HttpContext.Session.SetString("StudentName", studentResult.Student.FullName);
            HttpContext.Session.SetString("AccessCode", studentResult.Student.AccessCode);
            HttpContext.Session.SetString("ClassName", studentResult.Student.ClassName);
            HttpContext.Session.SetString("Role", "Student");

            _logger.LogInformation("Redirecting to SMainView.Main");
            return RedirectToAction("Main", "SMainView");
        }

        _logger.LogWarning("No user found with code: {Code}", code);
        ViewBag.Error = "Неверный код доступа. Проверьте код и попробуйте снова.";
        return View("~/Views/StudentViews/SingView.cshtml");
    }
}
