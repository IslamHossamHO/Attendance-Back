using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using V6.Data;

namespace V6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly ElsewedySchoolContext _context;

        public SessionController(ElsewedySchoolContext context)
        {
            _context = context;
        }

        // GET /api/Session/by-class/{classId}
        [HttpGet("by-class/{classId}")]
        public async Task<ActionResult> GetSessionsByClass(long classId)
        {
            try
            {
                var sessions = await _context.SubordinateTickets
                    .Include(st => st.Session)
                    .Where(st => st.ClassId == classId && st.Session != null && st.StatusId == 1)
                    .Select(st => new
                    {
                        id = st.Session!.Id,
                        sessionNo = st.Session.SessionNo,
                        name = $"Session {st.Session.SessionNo}",
                        fromDate = st.Session.FromDate,
                        toDate = st.Session.ToDate
                    })
                    .Distinct()
                    .OrderBy(s => s.sessionNo)
                    .ToListAsync();

                return Ok(sessions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Failed to fetch sessions: {ex.Message}" });
            }
        }

        // GET /api/Session
        [HttpGet]
        public async Task<ActionResult> GetAllSessions()
        {
            try
            {
                var sessions = await _context.Sessions
                    .Where(s => s.StatusId == 1) // Only active sessions
                    .Select(s => new
                    {
                        id = s.Id,
                        sessionNo = s.SessionNo,
                        name = $"Session {s.SessionNo}",
                        fromDate = s.FromDate,
                        toDate = s.ToDate
                    })
                    .OrderBy(s => s.sessionNo)
                    .ToListAsync();

                return Ok(sessions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Failed to fetch sessions: {ex.Message}" });
            }
        }
    }
}
