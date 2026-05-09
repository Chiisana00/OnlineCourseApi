using OnlineCourseApi.Models;

namespace OnlineCourseApi.Services;

public class DataStore
{
    public List<Course> Courses { get; } = new()
    {
        new Course { Id = 1, Title = "C# dla początkujących", Description = "Podstawy języka C#", Category = "Programowanie", Price = 99.99m, MaxStudents = 30 },
        new Course { Id = 2, Title = "ASP.NET Core Web API", Description = "Tworzenie REST API", Category = "Programowanie", Price = 149.99m, MaxStudents = 20 }
    };

    public List<Student> Students { get; } = new()
    {
        new Student { Id = 1, FirstName = "Jan", LastName = "Kowalski", Email = "jan@example.com" },
        new Student { Id = 2, FirstName = "Anna", LastName = "Nowak", Email = "anna@example.com" }
    };

    private int _nextCourseId = 3;
    private int _nextStudentId = 3;

    public int GetNextCourseId() => _nextCourseId++;
    public int GetNextStudentId() => _nextStudentId++;
}