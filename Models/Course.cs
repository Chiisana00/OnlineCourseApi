namespace OnlineCourseApi.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int MaxStudents { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacja wiele-do-wielu
    public List<Student> Students { get; set; } = new();
}