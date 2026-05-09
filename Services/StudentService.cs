using Microsoft.EntityFrameworkCore;
using OnlineCourseApi.Data;
using OnlineCourseApi.DTOs;
using OnlineCourseApi.Interfaces;
using OnlineCourseApi.Models;

namespace OnlineCourseApi.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _context;

    public StudentService(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<StudentDto> GetAll()
    {
        return _context.Students
            .Include(s => s.Courses)
            .Select(MapToDto)
            .ToList();
    }

    public StudentDto GetById(int id)
    {
        var student = _context.Students
            .Include(s => s.Courses)
            .FirstOrDefault(s => s.Id == id);

        if (student == null)
            throw new NotFoundException($"Student o ID {id} nie istnieje.");

        return MapToDto(student);
    }

    public StudentDto Create(CreateStudentDto dto)
    {
        if (_context.Students.Any(s => s.Email == dto.Email))
            throw new DomainException("Student z takim adresem email już istnieje.");

        var student = new Student
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email
        };

        _context.Students.Add(student);
        _context.SaveChanges();
        return MapToDto(student);
    }

    public StudentDto Update(int id, CreateStudentDto dto)
    {
        var student = _context.Students
            .Include(s => s.Courses)
            .FirstOrDefault(s => s.Id == id);

        if (student == null)
            throw new NotFoundException($"Student o ID {id} nie istnieje.");

        if (_context.Students.Any(s => s.Email == dto.Email && s.Id != id))
            throw new DomainException("Student z takim adresem email już istnieje.");

        student.FirstName = dto.FirstName;
        student.LastName = dto.LastName;
        student.Email = dto.Email;

        _context.SaveChanges();
        return MapToDto(student);
    }

    public void Delete(int id)
    {
        var student = _context.Students
            .Include(s => s.Courses)
            .FirstOrDefault(s => s.Id == id);

        if (student == null)
            throw new NotFoundException($"Student o ID {id} nie istnieje.");

        if (student.Courses.Count > 0)
            throw new DomainException("Nie można usunąć studenta który jest zapisany na kursy.");

        _context.Students.Remove(student);
        _context.SaveChanges();
    }

    private static StudentDto MapToDto(Student s) => new()
    {
        Id = s.Id,
        FirstName = s.FirstName,
        LastName = s.LastName,
        Email = s.Email,
        EnrolledCourseIds = s.Courses.Select(c => c.Id).ToList()
    };
}