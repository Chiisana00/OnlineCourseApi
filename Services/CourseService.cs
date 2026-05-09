using Microsoft.EntityFrameworkCore;
using OnlineCourseApi.Data;
using OnlineCourseApi.DTOs;
using OnlineCourseApi.Interfaces;
using OnlineCourseApi.Models;

namespace OnlineCourseApi.Services;

public class CourseService : ICourseService
{
    private readonly AppDbContext _context;

    public CourseService(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<CourseDto> GetAll()
    {
        return _context.Courses
            .Include(c => c.Students)
            .Select(MapToDto)
            .ToList();
    }

    public CourseDto GetById(int id)
    {
        var course = _context.Courses
            .Include(c => c.Students)
            .FirstOrDefault(c => c.Id == id);

        if (course == null)
            throw new NotFoundException($"Kurs o ID {id} nie istnieje.");

        return MapToDto(course);
    }

    public CourseDto Create(CreateCourseDto dto)
    {
        if (dto.Price < 0)
            throw new DomainException("Cena kursu nie może być ujemna.");

        if (dto.MaxStudents <= 0)
            throw new DomainException("Limit studentów musi być większy niż 0.");

        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            Price = dto.Price,
            MaxStudents = dto.MaxStudents
        };

        _context.Courses.Add(course);
        _context.SaveChanges();
        return MapToDto(course);
    }

    public CourseDto Update(int id, CreateCourseDto dto)
    {
        var course = _context.Courses
            .Include(c => c.Students)
            .FirstOrDefault(c => c.Id == id);

        if (course == null)
            throw new NotFoundException($"Kurs o ID {id} nie istnieje.");

        if (dto.Price < 0)
            throw new DomainException("Cena kursu nie może być ujemna.");

        if (dto.MaxStudents <= 0)
            throw new DomainException("Limit studentów musi być większy niż 0.");

        if (dto.MaxStudents < course.Students.Count)
            throw new DomainException($"Nie można zmniejszyć limitu poniżej liczby zapisanych studentów ({course.Students.Count}).");

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.Category = dto.Category;
        course.Price = dto.Price;
        course.MaxStudents = dto.MaxStudents;

        _context.SaveChanges();
        return MapToDto(course);
    }

    public void Delete(int id)
    {
        var course = _context.Courses
            .Include(c => c.Students)
            .FirstOrDefault(c => c.Id == id);

        if (course == null)
            throw new NotFoundException($"Kurs o ID {id} nie istnieje.");

        if (course.Students.Count > 0)
            throw new DomainException("Nie można usunąć kursu który ma zapisanych studentów.");

        _context.Courses.Remove(course);
        _context.SaveChanges();
    }

    public void Enroll(int courseId, int studentId)
    {
        var course = _context.Courses
            .Include(c => c.Students)
            .FirstOrDefault(c => c.Id == courseId);

        if (course == null)
            throw new NotFoundException($"Kurs o ID {courseId} nie istnieje.");

        var student = _context.Students.FirstOrDefault(s => s.Id == studentId);
        if (student == null)
            throw new NotFoundException($"Student o ID {studentId} nie istnieje.");

        if (course.Students.Any(s => s.Id == studentId))
            throw new DomainException("Student jest już zapisany na ten kurs.");

        if (course.Students.Count >= course.MaxStudents)
            throw new DomainException("Kurs osiągnął maksymalną liczbę uczestników.");

        course.Students.Add(student);
        _context.SaveChanges();
    }

    private static CourseDto MapToDto(Course c) => new()
    {
        Id = c.Id,
        Title = c.Title,
        Description = c.Description,
        Category = c.Category,
        Price = c.Price,
        MaxStudents = c.MaxStudents,
        EnrolledCount = c.Students.Count
    };
}