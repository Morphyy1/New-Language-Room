using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.StudentController;

public class SingViewController: Controller
{
    public IActionResult Sing() =>
        View("~/Views/StudentViews/SingView.cshtml");

    [HttpPost]
    public IActionResult Verify()
    {
        return RedirectToAction("Main", "SMainView"); 
    }
}