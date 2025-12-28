using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using V6.Data;
using V6.Models;

namespace V6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassesController : ControllerBase
    {
        private readonly ElsewedySchoolContext _context;

        public ClassesController(ElsewedySchoolContext context)
        {
            _context = context;
        }

        // GET /api/Classes
        [HttpGet]
        public async Task<ActionResult> GetAllClasses()
        {
            try
            {
                var classes = await _context.Classes
                    .Include(c => c.Grade)
                    .Where(c => c.StatusId == 1) // Only active classes
                    .Select(c => new
                    {
                        id = c.Id,
                        name = c.ClassName,
                        className = c.ClassName,
                        gradeId = c.GradeId,
                        gradeName = c.Grade.GradeName
                    })
                    .OrderBy(c => c.gradeId)
                    .ThenBy(c => c.name)
                    .ToListAsync();

                return Ok(classes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Failed to fetch classes: {ex.Message}" });
            }
        }

        // GET /api/Classes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult> GetClassById(long id)
        {
            try
            {
                var classEntity = await _context.Classes
                    .Include(c => c.Grade)
                    .Where(c => c.Id == id && c.StatusId == 1)
                    .Select(c => new
                    {
                        id = c.Id,
                        name = c.ClassName,
                        className = c.ClassName,
                        gradeId = c.GradeId,
                        gradeName = c.Grade.GradeName
                    })
                    .FirstOrDefaultAsync();

                if (classEntity == null)
                {
                    return NotFound(new { message = "Tbl_Class not found." });
                }

                return Ok(classEntity);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Failed to fetch class: {ex.Message}" });
            }
        }

        // GET /api/Classes/by-grade/{gradeId}
        [HttpGet("by-grade/{gradeId}")]
        public async Task<ActionResult> GetClassesByGrade(long gradeId)
        {
            try
            {
                var classes = await _context.Classes
                    .Include(c => c.Grade)
                    .Where(c => c.GradeId == gradeId && c.StatusId == 1)
                    .Select(c => new
                    {
                        id = c.Id,
                        name = c.ClassName,
                        className = c.ClassName,
                        gradeId = c.GradeId,
                        gradeName = c.Grade.GradeName
                    })
                    .OrderBy(c => c.name)
                    .ToListAsync();

                return Ok(classes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Failed to fetch classes: {ex.Message}" });
            }
        }
    }
}
