using System.ComponentModel.DataAnnotations;

namespace OnlineCourseApi.DTOs;

public class CreateCourseDto
{
    [Required(ErrorMessage = "Tytuł jest wymagany.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Tytuł musi mieć od 3 do 100 znaków.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Opis jest wymagany.")]
    [StringLength(500, ErrorMessage = "Opis nie może przekraczać 500 znaków.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategoria jest wymagana.")]
    public string Category { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Cena nie może być ujemna.")]
    public decimal Price { get; set; }

    [Range(1, 1000, ErrorMessage = "Limit studentów musi być między 1 a 1000.")]
    public int MaxStudents { get; set; }
}