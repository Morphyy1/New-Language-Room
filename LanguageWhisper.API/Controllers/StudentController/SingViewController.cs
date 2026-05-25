using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.StudentController;

public class SingViewController: Controller
{
    public IActionResult Sing() => View("~/Views/StudentViews/SingView.cshtml");
}