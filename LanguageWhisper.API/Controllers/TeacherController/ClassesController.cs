using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.TeacherController;

public class ClassesController: Controller
{
    public IActionResult Classes() => View("~/Views/TeacherViews/ClassesView.cshtml");
}