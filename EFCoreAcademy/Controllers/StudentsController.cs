using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFCoreAcademy.Data;
using EFCoreAcademy.Models;

namespace EFCoreAcademy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly AcademyContext _db;

    public StudentsController(AcademyContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetAll(CancellationToken ct = default)
    {
        var list = await _db.Students
            .Include(s => s.Course)
            .Include(s => s.Profile)
            .Include(s => s.Subjects)
            .AsNoTracking()
            .ToListAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Student>> GetById(int id, CancellationToken ct = default)
    {
        var student = await _db.Students
            .Include(s => s.Course)
            .Include(s => s.Profile)
            .Include(s => s.Subjects)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (student is null)
            return NotFound();

        return Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<Student>> Create([FromBody] CreateStudentRequest request, CancellationToken ct = default)
    {
        var courseExists = await _db.Courses.AnyAsync(c => c.Id == request.CourseId, ct);
        if (!courseExists)
            return BadRequest("CourseId не найден.");

        var student = new Student
        {
            Name = request.Name,
            Email = request.Email,
            CourseId = request.CourseId
        };

        if (!string.IsNullOrWhiteSpace(request.Bio) || request.DateOfBirth.HasValue)
        {
            student.Profile = new StudentProfile
            {
                Bio = request.Bio,
                DateOfBirth = request.DateOfBirth
            };
        }

        if (request.SubjectIds is { Count: > 0 })
        {
            var subjects = await _db.Subjects
                .Where(sub => request.SubjectIds.Contains(sub.Id))
                .ToListAsync(ct);
            foreach (var sub in subjects)
                student.Subjects.Add(sub);
        }

        _db.Students.Add(student);
        await _db.SaveChangesAsync(ct);

        await _db.Entry(student)
            .Reference(s => s.Course).LoadAsync(ct);
        await _db.Entry(student)
            .Collection(s => s.Subjects).LoadAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Student>> Update(int id, [FromBody] UpdateStudentRequest request, CancellationToken ct = default)
    {
        var student = await _db.Students
            .Include(s => s.Profile)
            .Include(s => s.Subjects)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (student is null)
            return NotFound();

        student.Name = request.Name;
        student.Email = request.Email;
        student.CourseId = request.CourseId;

        if (student.Profile is null && (request.Bio != null || request.DateOfBirth.HasValue))
            student.Profile = new StudentProfile { StudentId = id };
        if (student.Profile is not null)
        {
            student.Profile.Bio = request.Bio ?? student.Profile.Bio;
            student.Profile.DateOfBirth = request.DateOfBirth ?? student.Profile.DateOfBirth;
        }

        if (request.SubjectIds is not null)
        {
            student.Subjects.Clear();
            var subjects = await _db.Subjects
                .Where(sub => request.SubjectIds.Contains(sub.Id))
                .ToListAsync(ct);
            foreach (var sub in subjects)
                student.Subjects.Add(sub);
        }

        await _db.SaveChangesAsync(ct);
        await _db.Entry(student).Reference(s => s.Course).LoadAsync(ct);
        return Ok(student);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct = default)
    {
        var student = await _db.Students.FindAsync([id], ct);
        if (student is null)
            return NotFound();

        _db.Students.Remove(student);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}

public record CreateStudentRequest(string Name, string Email, int CourseId, string? Bio = null, DateOnly? DateOfBirth = null, List<int>? SubjectIds = null);
public record UpdateStudentRequest(string Name, string Email, int CourseId, string? Bio = null, DateOnly? DateOfBirth = null, List<int>? SubjectIds = null);
