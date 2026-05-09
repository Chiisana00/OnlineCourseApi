using OnlineCourseApi.DTOs;

namespace OnlineCourseApi.Interfaces;

public interface IStudentService
{
    IEnumerable<StudentDto> GetAll();
    StudentDto GetById(int id);
    StudentDto Create(CreateStudentDto dto);
    StudentDto Update(int id, CreateStudentDto dto);
    void Delete(int id);
}