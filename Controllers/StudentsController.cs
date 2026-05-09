using Microsoft.AspNetCore.Mvc;
using OnlineCourseApi.DTOs;
using OnlineCourseApi.Interfaces;
using OnlineCourseApi.Wrappers;

namespace OnlineCourseApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    // GET /api/v1/students
    [HttpGet]
    public ActionResult<ApiResponse<IEnumerable<StudentDto>>> GetAll()
    {
        var students = _studentService.GetAll();
        return Ok(ApiResponse<IEnumerable<StudentDto>>.Ok(students, "Lista studentów pobrana pomyślnie."));
    }

    // GET /api/v1/students/1
    [HttpGet("{id}")]
    public ActionResult<ApiResponse<StudentDto>> GetById(int id)
    {
        var student = _studentService.GetById(id);
        return Ok(ApiResponse<StudentDto>.Ok(student));
    }

    // POST /api/v1/students
    [HttpPost]
    public ActionResult<ApiResponse<StudentDto>> Create([FromBody] CreateStudentDto dto)
    {
        var created = _studentService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<StudentDto>.Ok(created, "Student utworzony pomyślnie."));
    }

    // PUT /api/v1/students/1
    [HttpPut("{id}")]
    public ActionResult<ApiResponse<StudentDto>> Update(int id, [FromBody] CreateStudentDto dto)
    {
        var updated = _studentService.Update(id, dto);
        return Ok(ApiResponse<StudentDto>.Ok(updated, "Student zaktualizowany pomyślnie."));
    }

    // DELETE /api/v1/students/1
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        _studentService.Delete(id);
        return NoContent();
    }
}