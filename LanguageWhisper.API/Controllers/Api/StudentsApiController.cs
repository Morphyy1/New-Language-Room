using LanguageWhisper.Application.DTOs;
using LanguageWhisper.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace LanguageWhisper.Controllers.Api;

[Route("api/students")]
[ApiController]
public class StudentsApiController : ControllerBase
{
    private readonly StudentService _studentService;

    public StudentsApiController(StudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] StudentLoginDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.AccessCode))
            return BadRequest(new { error = "Введите код доступа" });

        var result = await _studentService.LoginByCodeAsync(dto.AccessCode.Trim());

        if (result == null)
            return Unauthorized(new { error = "Неверный код доступа" });

        return Ok(result);
    }
}
