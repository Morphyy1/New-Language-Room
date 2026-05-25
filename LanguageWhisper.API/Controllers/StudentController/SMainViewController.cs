using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.StudentController;

public class SMainViewController: Controller
{
    public IActionResult Main() => View("~/Views/StudentViews/MainView.cshtml");
}