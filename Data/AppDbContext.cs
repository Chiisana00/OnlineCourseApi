using Microsoft.EntityFrameworkCore;
using OnlineCourseApi.Models;

namespace OnlineCourseApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Course> Courses { get; set; }
    public DbSet<Student> Students { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relacja wiele-do-wielu między Course i Student
        modelBuilder.Entity<Course>()
            .HasMany(c => c.Students)
            .WithMany(s => s.Courses)
            .UsingEntity(j => j.ToTable("CourseStudents"));

        // Dane startowe - używamy stałych dat
        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "C# dla początkujących", Description = "Podstawy języka C#", Category = "Programowanie", Price = 99.99m, MaxStudents = 30, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Course { Id = 2, Title = "ASP.NET Core Web API", Description = "Tworzenie REST API", Category = "Programowanie", Price = 149.99m, MaxStudents = 20, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, FirstName = "Jan", LastName = "Kowalski", Email = "jan@example.com", RegisteredAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Student { Id = 2, FirstName = "Anna", LastName = "Nowak", Email = "anna@example.com", RegisteredAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}