?using Microsoft.EntityFrameworkCore;
using V6.Data;
using V6.Models;
using V6.DTOs;
using V6.Interfaces;

namespace V6.Repos
{
    public class GradeRepository : IGradeRepository
    {
        private readonly ElsewedySchoolContext _context;
        public GradeRepository(ElsewedySchoolContext context)
        {
            _context = context;
        }

        public async Task<List<StudentProfileDto>> GetStudentsByGradeClassSessionAsync(string gradeName, string className, int sessionName)
        {
            // First, find the class that matches the grade and class name
            var classEntity = await _context.Classes
                .Include(c => c.Grade)
                .Include(c => c.StudentProfiles)
                .FirstOrDefaultAsync(c =>
                    c.ClassName == className &&
                    c.Grade.GradeName == gradeName &&
                    c.StatusId == 1); // Only active classes

            if (classEntity == null)
                return new List<StudentProfileDto>();

            // Check if there's a SubordinateTicket linking this class with the session
            var sessionExists = await _context.SubordinateTickets
                .Include(st => st.Session)
                .AnyAsync(st => 
                    st.ClassId == classEntity.Id &&
                    st.Session != null &&
                    st.Session.SessionNo == sessionName &&
                    st.StatusId == 1); // Only active tickets

            // If no session relationship exists, still return students but log a warning
            if (!sessionExists)
            {
                // For now, we'll be lenient and return students even if session relationship doesn't exist
                // This allows the system to work with sessions 1-8 even if not all are properly linked
                Console.WriteLine($"Warning: No SubordinateTicket found for Tbl_Class {className}, Grade {gradeName}, Session {sessionName}");
            }

            return classEntity.StudentProfiles.Select(sp => new StudentProfileDto
            {
                Id = sp.Id,
                Name = sp.Name,
                Email = sp.Email,
                PhoneNumber = sp.PhoneNumber,
                Age = sp.Age,
                City = sp.City,
                Country = sp.Country,
                DaysAbsent = sp.DaysAbsent,
                ClassId = sp.ClassId,
                ClassName = classEntity.ClassName,
                GradeName = classEntity.Grade.GradeName
            }).ToList();
        }

    }
}
