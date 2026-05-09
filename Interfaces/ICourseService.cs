using OnlineCourseApi.DTOs;

namespace OnlineCourseApi.Interfaces;

public interface ICourseService
{
    IEnumerable<CourseDto> GetAll();
    CourseDto GetById(int id);
    CourseDto Create(CreateCourseDto dto);
    CourseDto Update(int id, CreateCourseDto dto);
    void Delete(int id);
    void Enroll(int courseId, int studentId);
}