using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFCoreAcademy.Data;
using EFCoreAcademy.Models;

namespace EFCoreAcademy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AcademyContext _db;

    public CoursesController(AcademyContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetAll(CancellationToken ct = default)
    {
        var list = await _db.Courses
            .AsNoTracking()
            .ToListAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Course>> GetById(int id, CancellationToken ct = default)
    {
        var course = await _db.Courses
            .Include(c => c.Students)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (course is null)
            return NotFound();

        return Ok(course);
    }

    [HttpPost]
    public async Task<ActionResult<Course>> Create([FromBody] CreateCourseRequest request, CancellationToken ct = default)
    {
        var course = new Course
        {
            Name = request.Name,
            Description = request.Description
        };
        _db.Courses.Add(course);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Course>> Update(int id, [FromBody] UpdateCourseRequest request, CancellationToken ct = default)
    {
        var course = await _db.Courses.FindAsync([id], ct);
        if (course is null)
            return NotFound();

        course.Name = request.Name;
        course.Description = request.Description;
        await _db.SaveChangesAsync(ct);
        return Ok(course);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct = default)
    {
        var course = await _db.Courses.FindAsync([id], ct);
        if (course is null)
            return NotFound();

        var hasStudents = await _db.Students.AnyAsync(s => s.CourseId == id, ct);
        if (hasStudents)
            return BadRequest("Нельзя удалить курс, к которому привязаны студенты. Сначала смените им курс.");

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}

public record CreateCourseRequest(string Name, string? Description = null);
public record UpdateCourseRequest(string Name, string? Description = null);
