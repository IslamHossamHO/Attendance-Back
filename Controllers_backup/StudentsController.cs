// Controllers/StudentsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using V6.Data;
using V6.Models;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly ElsewedySchoolContext _context;

    public StudentsController(ElsewedySchoolContext context)
    {
        _context = context;
    }

    // GET: api/students/Junior%201
    [HttpGet("{classId}")]
    public async Task<ActionResult<IEnumerable<StudentProfile>>> GetStudentsByClass(int classId)
    {
        if (classId == null)
        {
            return BadRequest("A class ID must be provided.");
        }

        var students = await _context.StudentProfiles
                                     .Where(s => s.ClassId == classId)
                                     .ToListAsync();

        if (students == null || !students.Any())
        {
            return NotFound("No students found for this class.");
        }

        return Ok(students);
    }
}
