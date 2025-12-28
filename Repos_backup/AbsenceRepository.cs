using Microsoft.EntityFrameworkCore;
using V6.Data;
using V6.DTOs;
using V6.Interfaces;
using V6.Models;

namespace V6.Repos
{
    public class AbsenceRepository : IAbsenceRepository
    {
        private readonly ElsewedySchoolContext _context;
        public AbsenceRepository(ElsewedySchoolContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AbsenceRecordDto>> GetAllAsync()
        {
            return await _context.AbsenceRecords
                .Include(a => a.Student)
                .Include(a => a.Class)
                    .ThenInclude(c => c.Grade)
                .Select(a => new AbsenceRecordDto
                {
                    Id = a.Id,
                    StudentId = a.StudentId,
                    StudentName = a.Student.FullNameEn,
                    Date = a.Data,
                    Session = a.Session,
                    ClassId = a.ClassId,
                    ClassName = a.Class.ClassName,
                    GradeName = a.Class.Grade.GradeName
                })
                .ToListAsync();
        }

        public async Task<AbsenceRecordDto?> GetByIdAsync(int id)
        {
            var a = await _context.AbsenceRecords
                .Include(a => a.Student)
                .Include(a => a.Class)
                    .ThenInclude(c => c.Grade)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (a == null) return null;
            return new AbsenceRecordDto
            {
                Id = a.Id,
                StudentId = a.StudentId,
                StudentName = a.Student.FullNameEn,
                Date = a.Data,
                Session = a.Session,
                ClassId = a.ClassId,
                ClassName = a.Class.ClassName,
                GradeName = a.Class.Grade.GradeName
            };
        }

        public async Task AddAsync(CreateAbsenceRecordDto dto)
        {

            var record = new AbsenceRecord
            {
                StudentId = dto.StudentId,
                Data = dto.Date,
                Session = dto.Session,
                ClassId = dto.ClassId
            };
            _context.AbsenceRecords.Add(record);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var record = await _context.AbsenceRecords.FindAsync(id);
            if (record != null)
            {
                _context.AbsenceRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
        }
    }
}
