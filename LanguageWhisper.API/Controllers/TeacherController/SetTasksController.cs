using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.TeacherController;

public class SetTasksController: Controller
{
    public IActionResult SetTasksView() => View("~/Views/TeacherViews/SetTasksView.cshtml");
}