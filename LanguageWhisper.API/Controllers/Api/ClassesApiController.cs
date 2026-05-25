using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.Api;

[Route("api/classes")]
[ApiController]
public class ClassesApiController : ControllerBase
{
    private readonly ClassService _classService;
    private readonly StudentService _studentService;

    public ClassesApiController(ClassService classService, StudentService studentService)
    {
        _classService = classService;
        _studentService = studentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetClasses()
    {
        var classes = await _classService.GetAllClassesAsync(0);
        return Ok(classes);
    }

    [HttpPost]
    public async Task<IActionResult> CreateClass([FromBody] CreateClassDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ClassName))
            return BadRequest(new { error = "Введите название класса" });

        var cls = await _classService.CreateClassAsync(dto, 0);
        return Ok(cls);
    }

    [HttpGet("{classId}/students")]
    public async Task<IActionResult> GetStudents(int classId)
    {
        var students = await _studentService.GetStudentsByClassIdAsync(classId);
        return Ok(students);
    }

    [HttpPost("{classId}/students")]
    public async Task<IActionResult> AddStudent(int classId, [FromBody] CreateStudentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return BadRequest(new { error = "Введите ФИО ученика" });

        var cls = await _classService.GetClassByIdAsync(classId);
        if (cls == null)
            return NotFound(new { error = "Класс не найден" });

        var student = await _studentService.CreateStudentAsync(classId, dto, cls.ClassName);
        return Ok(student);
    }

    [HttpPost("{classId}/assign-task")]
    public async Task<IActionResult> AssignTask(int classId, [FromBody] AssignTaskDto dto)
    {
        var cls = await _classService.GetClassByIdAsync(classId);
        if (cls == null)
            return NotFound(new { error = "Класс не найден" });

        return Ok(new { message = "Задание назначено классу" });
    }
}
