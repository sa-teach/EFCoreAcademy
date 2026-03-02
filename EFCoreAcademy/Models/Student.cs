namespace EFCoreAcademy.Models;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public StudentProfile? Profile { get; set; }

    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
