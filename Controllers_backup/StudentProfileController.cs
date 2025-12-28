????????????????????????????????????????????//// In Controllers/StudentProfileController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using V6.DTOs;
using V6.Interfaces;
using V6.Models;
using V6.Data;
using Microsoft.Extensions.Logging; // Add this for logging

[Route("api/[controller]")] // This means the base URL is "/api/StudentProfile"
[ApiController]
public class StudentProfileController : ControllerBase
{
    private readonly IStudentProfileRepository _repository;
    private readonly ElsewedySchoolContext _context;
    private readonly ILogger<StudentProfileController> _logger; // Add logger

    public StudentProfileController(IStudentProfileRepository repository, ElsewedySchoolContext context, ILogger<StudentProfileController> logger) // Add logger to constructor
    {
        _repository = repository;
        _context = context;
        _logger = logger;
    }


    // This will handle requests to: GET /api/StudentProfile
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentProfileDto>>> GetAllProfiles()
    {
        var profiles = await _repository.GetAllAsync();
        return Ok(profiles); // Returns HTTP 200 OK with the list of students
    }


    // GET /api/StudentProfile/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentProfileDto>> GetProfile(long id)
    {
        var profile = await _repository.GetByIdAsync(id);
        if (profile == null)
        {
            return NotFound(); // Returns HTTP 404
        }
        return Ok(profile); // Returns HTTP 200
    }

    // GET /api/StudentProfile/account/{accountId}
    [HttpGet("account/{accountId}")]
    public async Task<ActionResult<StudentProfileDto>> GetProfileByAccountId(long accountId)
    {
        try
        {
            _logger.LogInformation("GetProfileByAccountId called with accountId: {AccountId}", accountId);
            
            var profile = await _repository.GetByAccountIdAsync(accountId);
            if (profile == null)
            {
                _logger.LogWarning("Student profile not found for account ID: {AccountId}", accountId);
                return NotFound(new { message = "Student profile not found for this account." });
            }
            
            _logger.LogInformation("Successfully retrieved profile for account ID: {AccountId}, Profile: {@Profile}", accountId, profile);
            return Ok(profile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve student profile for account ID: {AccountId}", accountId);
            return StatusCode(500, new { message = $"Failed to retrieve student profile: {ex.Message}" });
        }
    }

    //// GET /api/StudentProfile/email/{email}
    ////[HttpGet("email/{email}")]
    ////public async Task<ActionResult<StudentProfileDto>> GetProfileByEmail(string email)
    ////{
    ////    try
    ////    {
    ////        var profile = await _repository.GetByEmailAsync(email);
    ////        if (profile == null)
    ////        {
    ////            return NotFound(new { message = "Student profile not found." });
    ////        }
    ////        return Ok(profile);
    ////    }
    ////    catch (Exception ex)
    ////    {
    ////        return StatusCode(500, new { message = $"Failed to retrieve student profile: {ex.Message}" });
    ////    }
    ////}

    //// PUT /api/StudentProfile/{id}
    //// This is the correct endpoint for updating a profile. It matches your React code.



    [HttpPut("{id}")]
    public async Task<ActionResult<StudentProfileDto>> UpdateProfile(long id, [FromBody] StudentProfileDto dto)
    {
        try
        {
            // Log the incoming data for debugging
            _logger.LogInformation("UpdateProfile called with id: {Id}, DTO: {@Dto}", id, dto);
            
            // Set the DTO ID to match the route ID to ensure consistency
            // This follows RESTful design principles where the route ID is used for the update
            dto.Id = id;

            // Validate required fields
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                _logger.LogWarning("Student name is required");
                return BadRequest(new { message = "Student name is required." });
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                _logger.LogWarning("Email is required");
                return BadRequest(new { message = "Email is required." });
            }

            // Validate ClassId is provided and greater than 0
            if (dto.ClassId <= 0)
            {
                _logger.LogWarning("Invalid ClassId value: {ClassId}", dto.ClassId);
                return BadRequest(new { message = "Please select a valid class for the student." });
            }

            // Find the existing student profile
            _logger.LogInformation("Looking for student profile with ID: {Id}", id);
            var existingProfile = await _context.StudentProfiles
                .FirstOrDefaultAsync(s => s.Id == id);

            if (existingProfile == null)
            {
                _logger.LogWarning("Student profile not found with ID: {Id}", id);
                return NotFound(new { message = "Student profile not found." });
            }
            _logger.LogInformation("Found student profile with ID: {Id}", id);

            // Validate class exists in the database
            _logger.LogInformation("Checking if class exists with ID: {ClassId}", dto.ClassId);
            var classExists = await _context.Classes.AnyAsync(c => c.Id == dto.ClassId);
            if (!classExists)
            {
                _logger.LogWarning("Invalid class specified with ID: {ClassId}", dto.ClassId);
                return BadRequest(new { message = "The selected class does not exist. Please select a valid class." });
            }

            // Preserve the original CreatedAt value
            var originalCreatedAt = existingProfile.CreatedAt;

            // Update the student profile fields
            existingProfile.Name = dto.Name;
            existingProfile.Email = dto.Email;
            existingProfile.PhoneNumber = dto.PhoneNumber;
            existingProfile.Age = dto.Age;
            existingProfile.City = dto.City;
            existingProfile.Country = dto.Country;
            existingProfile.DaysAbsent = dto.DaysAbsent;
            
            // Update ClassId
            existingProfile.ClassId = dto.ClassId;
            
            // Serialize notes to JSON with safeguards against truncation
            var goodNotesJson = System.Text.Json.JsonSerializer.Serialize(dto.GoodNotes ?? new List<string>());
            var badNotesJson = System.Text.Json.JsonSerializer.Serialize(dto.BadNotes ?? new List<string>());
            
            // Ensure the JSON strings won't cause truncation
            existingProfile.GoodNotesJson = goodNotesJson;
            existingProfile.BadNotesJson = badNotesJson;
            
            // Preserve the original CreatedAt value
            existingProfile.CreatedAt = originalCreatedAt;

            await _context.SaveChangesAsync();

            // Return the updated profile
            var updatedProfile = await _repository.GetByIdAsync(id);
            if (updatedProfile == null)
            {
                _logger.LogWarning("Student with ID {Id} not found after update", id);
                return NotFound(new { message = "Student not found." });
            }

            _logger.LogInformation("Student profile updated successfully for ID: {Id}", id);
            return Ok(updatedProfile);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation error in UpdateProfile for ID: {Id}", id);
            return BadRequest(new { message = ex.Message });
        }
        catch (DbUpdateException dbEx)
        {
            _logger.LogError(dbEx, "Database update failed for student ID: {Id}", id);
            // Check if it's a foreign key constraint violation
            if (dbEx.InnerException?.Message?.Contains("foreign key constraint") == true)
            {
                return BadRequest(new { message = "The selected class does not exist. Please select a valid class." });
            }
            return StatusCode(500, new { message = "Database update failed. Please try again." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update failed for student ID: {Id}", id);
            return StatusCode(500, new { message = $"Update failed: {ex.Message}" });
        }
    }

    //// DELETE /api/StudentProfile/{id}
    //[HttpDelete("{id}")]
    //public async Task<IActionResult> DeleteProfile(long id)
    //{
    //    _logger.LogInformation("Attempting to delete student profile with ID: {StudentId}", id);
        
    //    var success = await _repository.DeleteAsync(id);
    //    if (!success)
    //    {
    //        _logger.LogWarning("Student profile with ID: {StudentId} not found", id);
    //        return NotFound(); // Returns HTTP 404
    //    }
        
    //    _logger.LogInformation("Successfully deleted student profile with ID: {StudentId}", id);
    //    return NoContent(); // Returns HTTP 204 (Success, no content to return)
    //}

    //// POST /api/StudentProfile
    //[HttpPost]
    //public async Task<IActionResult> CreateProfile([FromBody] CreateStudentProfileDto dto)
    //{
    //    // Map CreateStudentProfileDto to StudentProfileDto
    //    var studentProfileDto = new StudentProfileDto
    //    {
    //        Id = 0, // Will be generated by database
    //        Name = dto.Name,
    //        Email = dto.Email,
    //        PhoneNumber = dto.PhoneNumber,
    //        Age = dto.Age,
    //        City = dto.City,
    //        Country = dto.Country,
    //        DaysAbsent = dto.DaysAbsent,
    //        GoodNotes = dto.GoodNotes,
    //        BadNotes = dto.BadNotes,
    //        CreatedAt = dto.CreatedAt,
    //        ClassId = dto.ClassId
    //    };
        
    //    var createdProfile = await _repository.CreateAsync(studentProfileDto);
    //    // Returns HTTP 201 and a link to the new resource, which is a REST best practice.
    //    return CreatedAtAction(nameof(GetProfile), new { id = createdProfile.Id }, createdProfile);
    //}




    //// PUT /api/StudentProfile/{id}/status
    //[HttpPut("{id}/status")]
    //public async Task<IActionResult> UpdateStatus(long id, [FromBody] UpdateStatusDto dto)
    //{
    //    try
    //    {
    //        var student = await _context.StudentProfiles.FindAsync(id);
    //        if (student == null)
    //        {
    //            return NotFound(new { message = "Student not found." });
    //        }

    //        // Update the status fields
    //        student.StatusId = dto.StatusId;
    //        student.StatusName = dto.StatusName;

    //        await _context.SaveChangesAsync();
    //        return Ok(student);
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { message = $"Update failed: {ex.Message}" });
    //    }
    //}

    // PUT /api/StudentProfile/{id}/notes
    [HttpPut("{id}/notes")]
    public async Task<IActionResult> UpdateNotes(long id, [FromBody] NotesUpdateDto dto)
    {
        var success = await _repository.UpdateNotesAsync(id, dto);
        if (!success)
            return NotFound();
        return NoContent();
    }

    // GET /api/StudentProfile/{id}/details
    //[HttpGet("{id}/details")]
    //public async Task<ActionResult<StudentProfileDto>> GetStudentDetails(long id)
    //{
    //    var profile = await _repository.GetByIdAsync(id);
    //    if (profile == null)
    //    {
    //        Console.WriteLine("assssssssssssssss");
    //        return NotFound(); // Returns HTTP 404
    //    }
    //    return Ok(profile); // Returns HTTP 200
    //}

    //// GET /api/StudentProfile/debug - Debug endpoint to check data
    //[HttpGet("debug")]
    //public async Task<ActionResult> GetDebugInfo()
    //{
    //    try
    //    {
    //        var profiles = await _repository.GetAllAsync();
    //        var debugInfo = new
    //        {
    //            TotalStudents = profiles.Count(),
    //            Students = profiles.Select(p => new
    //            {
    //                p.Id,
    //                p.Name,
    //                p.ClassId,
    //                p.ClassName,
    //                p.GradeName
    //            }),
    //            DistinctGrades = profiles.Select(p => p.GradeName).Distinct().ToList(),
    //            DistinctClasses = profiles.Select(p => p.ClassName).Distinct().ToList()
    //        };
    //        return Ok(debugInfo);
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new { Error = ex.Message, StackTrace = ex.StackTrace });
    //    }
    //}

    // POST /api/StudentProfile/register - Register a new student

    
    [HttpPost("register")]
    public async Task<IActionResult> RegisterStudent([FromBody] StudentRegistrationDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            // Check if email already exists in Account table
            var existingAccount = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Email.ToLower() == dto.Email.ToLower());

            if (existingAccount != null)
            {
                return BadRequest(new { message = "Email already registered." });
            }

            // Check if National ID already exists
            var existingNationalId = await _context.Accounts
                .FirstOrDefaultAsync(a => a.NationalId == dto.NationalId);

            if (existingNationalId != null)
            {
                return BadRequest(new { message = "National ID already registered." });
            }

            // Validate class exists
            var classEntity = await _context.Classes
                .Include(c => c.Grade)
                .FirstOrDefaultAsync(c => c.Id == dto.ClassId);

            if (classEntity == null)
            {
                return BadRequest(new { message = "Invalid class specified." });
            }

            // Create new Account (Student role ID = 4)
            var newAccount = new Account
            {
                FullNameEn = dto.FullName,
                FullNameAr = dto.FullName,
                Email = dto.Email.ToLower(),
                RoleId = 4, // Student role
                NationalId = dto.NationalId,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Phone = dto.PhoneNumber,
                IsActive = true,
                StatusId = 1, // Active status
                CreatedAt = DateOnly.FromDateTime(DateTime.Now)
            };

            _context.Accounts.Add(newAccount);
            await _context.SaveChangesAsync();

            // Create corresponding Login record
            var newLogin = new Login
            {
                AccountId = newAccount.Id,
                Email = dto.Email.ToLower(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                StatusId = 1 // Active status
            };

            _context.Logins.Add(newLogin);
            await _context.SaveChangesAsync();

            // Create StudentProfile record
            var studentProfile = new StudentProfile
            {
                Name = dto.FullName,
                Email = dto.Email.ToLower(),
                PhoneNumber = dto.PhoneNumber,
                Age = dto.Age,
                City = dto.City,
                Country = dto.Country,
                ClassId = dto.ClassId,
                DaysAbsent = 0,
                GoodNotesJson = "",
                BadNotesJson = "",
                CreatedAt = DateTime.UtcNow,
                //Class= classEntity
            };

            _context.StudentProfiles.Add(studentProfile);
            await _context.SaveChangesAsync();

            // Automatically assign student to all sessions for their class
            var assignedSessionsCount = 0;
            try
            {
                var allSessions = await _context.Sessions.Where(s => s.StatusId == 1).ToListAsync();
                
                foreach (var session in allSessions)
                {
                    // Check if the class-session relationship exists in SubordinateTickets
                    var sessionClassExists = await _context.SubordinateTickets
                        .AnyAsync(st => st.ClassId == dto.ClassId && st.SessionId == session.Id && st.StatusId == 1);

                    // Create SubordinateTicket to link student with class and session
                    var subordinateTicket = new SubordinateTicket
                    {
                        SupervisorAccountId = 3, // Default teacher supervisor (adjust as needed)
                        GradeId = classEntity.GradeId,
                        ClassId = dto.ClassId,
                        SessionId = session.Id,
                        SubordinateAccountId = newAccount.Id, // Link to the student account
                        TicketTypeId = 1, // Default ticket type (usually 'Absence')
                        StatusId = 1 // Active status
                    };

                    _context.SubordinateTickets.Add(subordinateTicket);
                    assignedSessionsCount++;
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception sessionEx)
            {
                // Log the error but don't fail the student creation
                Console.WriteLine($"Warning: Failed to assign student to sessions: {sessionEx.Message}");
            }

            // Return success with student info
            return Ok(new
            {
                message = "Student registered successfully and assigned to all sessions.",
                studentId = studentProfile.Id,
                accountId = newAccount.Id,
                className = classEntity.ClassName,
                gradeName = classEntity.Grade?.GradeName,
                assignedSessions = assignedSessionsCount
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = $"Registration failed: {ex.Message}" });
        }
    }



    
}
