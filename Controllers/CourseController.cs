using Microsoft.AspNetCore.Mvc;
using OnlineCourseApi.DTOs;
using OnlineCourseApi.Interfaces;
using OnlineCourseApi.Wrappers;

namespace OnlineCourseApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    // GET /api/v1/courses
    [HttpGet]
    public ActionResult<ApiResponse<IEnumerable<CourseDto>>> GetAll()
    {
        var courses = _courseService.GetAll();
        return Ok(ApiResponse<IEnumerable<CourseDto>>.Ok(courses, "Lista kursów pobrana pomyślnie."));
    }

    // GET /api/v1/courses/1
    [HttpGet("{id}")]
    public ActionResult<ApiResponse<CourseDto>> GetById(int id)
    {
        var course = _courseService.GetById(id);
        return Ok(ApiResponse<CourseDto>.Ok(course));
    }

    // POST /api/v1/courses
    [HttpPost]
    public ActionResult<ApiResponse<CourseDto>> Create([FromBody] CreateCourseDto dto)
    {
        var created = _courseService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            ApiResponse<CourseDto>.Ok(created, "Kurs utworzony pomyślnie."));
    }

    // PUT /api/v1/courses/1
    [HttpPut("{id}")]
    public ActionResult<ApiResponse<CourseDto>> Update(int id, [FromBody] CreateCourseDto dto)
    {
        var updated = _courseService.Update(id, dto);
        return Ok(ApiResponse<CourseDto>.Ok(updated, "Kurs zaktualizowany pomyślnie."));
    }

    // DELETE /api/v1/courses/1
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        _courseService.Delete(id);
        return NoContent();
    }

    // POST /api/v1/courses/1/enroll/2
    [HttpPost("{courseId}/enroll/{studentId}")]
    public ActionResult<ApiResponse<string>> Enroll(int courseId, int studentId)
    {
        _courseService.Enroll(courseId, studentId);
        return Ok(ApiResponse<string>.Ok("Student zapisany na kurs."));
    }
}