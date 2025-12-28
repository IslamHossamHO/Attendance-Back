????????????????????????????????????// In Repos/StudentProfileRepository.cs
using Microsoft.EntityFrameworkCore;
using V6.Data;
using V6.Data;
using V6.DTOs;
using V6.Interfaces;
using V6.Models;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace V6.Repos
{
    public class StudentProfileRepository : IStudentProfileRepository
    {
        private readonly ElsewedySchoolContext _context;
        private readonly ILogger<StudentProfileRepository> _logger;

        public StudentProfileRepository(ElsewedySchoolContext context, ILogger<StudentProfileRepository> logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task<IEnumerable<StudentProfileDto>> GetAllAsync()
        {
            // Include Tbl_Class and Grade information to provide grade data
            // Use left join to include students even if they don't have class/grade assigned
            return await _context.StudentProfiles
                .Include(s => s.Class)
                 .ThenInclude(c => c.Grade)
                .Select(student => new StudentProfileDto
                {
                    // Map the entity properties to the DTO properties
                    Id = student.Id,
                    Name = student.Name,
                    Email = student.Email,
                    PhoneNumber = student.PhoneNumber,
                    Age = student.Age,
                    City = student.City,
                    Country = student.Country,
                    DaysAbsent = student.DaysAbsent,
                    ClassId = student.ClassId,
                    ClassName = student.Class != null ? student.Class.ClassName : "Unassigned",
                    GradeName = student.Class != null && student.Class.Grade != null ? student.Class.Grade.GradeName : "Unassigned"
                })
                .ToListAsync(); // Executes the query and returns the list
        }


        // GET a single profile by ID
        public async Task<StudentProfileDto?> GetByIdAsync(long id)
        {
            var student = await _context.StudentProfiles
                .Include(s => s.Class)
                    .ThenInclude(c => c.Grade)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return null;

            // Map Entity to DTO
            return new StudentProfileDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Age = student.Age,
                City = student.City,
                Country = student.Country,
                DaysAbsent = student.DaysAbsent,
                GoodNotes = string.IsNullOrEmpty(student.GoodNotesJson) ? new List<string>() :
                    JsonSerializer.Deserialize<List<string>>(student.GoodNotesJson) ?? new List<string>(),
                BadNotes = string.IsNullOrEmpty(student.BadNotesJson) ? new List<string>() :
                    JsonSerializer.Deserialize<List<string>>(student.BadNotesJson) ?? new List<string>(),
                ClassId = student.ClassId,
                ClassName = student.Class?.ClassName ?? "Unassigned",
                GradeName = student.Class?.Grade?.GradeName ?? "Unassigned",
                CreatedAt = student.CreatedAt
            };
        }

        //}

        //// GET a single profile by Email
        //public async Task<StudentProfileDto?> GetByEmailAsync(string email)
        //{
        //    var student = await _context.StudentProfiles
        //        .Include(s => s.Class)
        //            .ThenInclude(c => c.Grade)
        //        .FirstOrDefaultAsync(s => s.Email.ToLower() == email.ToLower());

        //    if (student == null) return null;

        //    // Map Entity to DTO
        //    return new StudentProfileDto
        //    {
        //        Id = student.Id,
        //        Name = student.Name,
        //        Email = student.Email,
        //        PhoneNumber = student.PhoneNumber,
        //        Age = student.Age,
        //        City = student.City,
        //        Country = student.Country,
        //        DaysAbsent = student.DaysAbsent,
        //        GoodNotes = string.IsNullOrEmpty(student.GoodNotesJson) ? new List<string>() : 
        //            JsonSerializer.Deserialize<List<string>>(student.GoodNotesJson) ?? new List<string>(),
        //        BadNotes = string.IsNullOrEmpty(student.BadNotesJson) ? new List<string>() : 
        //            JsonSerializer.Deserialize<List<string>>(student.BadNotesJson) ?? new List<string>(),
        //        ClassId = student.ClassId,
        //        ClassName = student.Class?.ClassName ?? "Unassigned",
        //        GradeName = student.Class?.Grade?.GradeName ?? "Unassigned",
        //        CreatedAt = student.CreatedAt
        //    };
        //}

        // GET a single profile by Account ID
        public async Task<StudentProfileDto?> GetByAccountIdAsync(long accountId)
        {
            // First, find the account by ID to get the email
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == accountId);

            if (account == null) return null;

            // Then, find the student profile by email
            var student = await _context.StudentProfiles
                .Include(s => s.Class)
                    .ThenInclude(c => c.Grade)
                .FirstOrDefaultAsync(s => s.Email.ToLower() == account.Email.ToLower());

            if (student == null) return null;

            // Map Entity to DTO
            return new StudentProfileDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                PhoneNumber = student.PhoneNumber,
                Age = student.Age,
                City = student.City,
                Country = student.Country,
                DaysAbsent = student.DaysAbsent,
                GoodNotes = string.IsNullOrEmpty(student.GoodNotesJson) ? new List<string>() : 
                    JsonSerializer.Deserialize<List<string>>(student.GoodNotesJson) ?? new List<string>(),
                BadNotes = string.IsNullOrEmpty(student.BadNotesJson) ? new List<string>() : 
                    JsonSerializer.Deserialize<List<string>>(student.BadNotesJson) ?? new List<string>(),
                ClassId = student.ClassId,
                ClassName = student.Class?.ClassName ?? "Unassigned",
                GradeName = student.Class?.Grade?.GradeName ?? "Unassigned",
                CreatedAt = student.CreatedAt
            };
        }

        // UPDATE only the notes
        public async Task<bool> UpdateNotesAsync(long id, NotesUpdateDto dto)
        {
            var student = await _context.StudentProfiles.FindAsync(id);
            if (student == null) return false; // Not found

            // Handle null values in the DTO and prevent truncation
            var goodNotesJson = JsonSerializer.Serialize(dto.GoodNotes ?? new List<string>());
            var badNotesJson = JsonSerializer.Serialize(dto.BadNotes ?? new List<string>());
            
            // Ensure the JSON strings won't cause truncation
            student.GoodNotesJson = goodNotesJson;
            student.BadNotesJson = badNotesJson;

            await _context.SaveChangesAsync();
            return true;
        }
    }

}
