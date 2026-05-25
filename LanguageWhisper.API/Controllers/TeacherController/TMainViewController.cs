using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.TeacherController;

public class TMainViewController: Controller
{
    public IActionResult Main() => View("~/Views/TeacherViews/MainView.cshtml");
} 