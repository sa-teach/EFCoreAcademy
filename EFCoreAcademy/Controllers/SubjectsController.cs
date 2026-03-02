using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFCoreAcademy.Data;
using EFCoreAcademy.Models;

namespace EFCoreAcademy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubjectsController : ControllerBase
{
    private readonly AcademyContext _db;

    public SubjectsController(AcademyContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Subject>>> GetAll(CancellationToken ct = default)
    {
        var list = await _db.Subjects
            .AsNoTracking()
            .ToListAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Subject>> GetById(int id, CancellationToken ct = default)
    {
        var subject = await _db.Subjects
            .Include(s => s.Students)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (subject is null)
            return NotFound();

        return Ok(subject);
    }

    [HttpPost]
    public async Task<ActionResult<Subject>> Create([FromBody] CreateSubjectRequest request, CancellationToken ct = default)
    {
        var subject = new Subject
        {
            Name = request.Name,
            Credits = request.Credits
        };
        _db.Subjects.Add(subject);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = subject.Id }, subject);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Subject>> Update(int id, [FromBody] UpdateSubjectRequest request, CancellationToken ct = default)
    {
        var subject = await _db.Subjects.FindAsync([id], ct);
        if (subject is null)
            return NotFound();

        subject.Name = request.Name;
        subject.Credits = request.Credits;
        await _db.SaveChangesAsync(ct);
        return Ok(subject);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct = default)
    {
        var subject = await _db.Subjects.FindAsync([id], ct);
        if (subject is null)
            return NotFound();

        _db.Subjects.Remove(subject);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}

public record CreateSubjectRequest(string Name, int Credits);
public record UpdateSubjectRequest(string Name, int Credits);
