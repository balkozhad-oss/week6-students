using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Week6;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Атыңызды енгізіңіз."), StringLength(80)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Тегіңізді енгізіңіз."), StringLength(80)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Мамандықты енгізіңіз."), StringLength(120)]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = "";

    public string? ProfileImagePath { get; set; }
}

public class SchoolDb(DbContextOptions<SchoolDb> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
}

public record StudentList(IReadOnlyList<Student> Students, string Search, int Page, int TotalPages);
