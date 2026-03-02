namespace EFCoreAcademy.Models;

public class StudentProfile
{
    public int Id { get; set; }
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }
    public DateOnly? DateOfBirth { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
}
