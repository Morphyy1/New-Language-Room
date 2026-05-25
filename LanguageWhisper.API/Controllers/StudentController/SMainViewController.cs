using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.StudentController;

public class SMainViewController: Controller
{
    public IActionResult Main() => View("~/Views/StudentViews/MainView.cshtml");
    
    [HttpPost]
    public IActionResult LogOut()
    {
        return RedirectToAction("Sing", "SingView");
    }
}