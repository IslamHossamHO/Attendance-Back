?????????using Microsoft.EntityFrameworkCore;
using V6.Data;
using V6.Interfaces;
using V6.Models;

namespace V6.Repos
{
    public class ReportRepository : IReportRepository
    {
        private readonly ElsewedySchoolContext _context;

        public ReportRepository(ElsewedySchoolContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ReportSpecialist>> GetAllReportsAsync()
        {
            return await _context.Reports
                .Include(r => r.Status)
                .OrderByDescending(r => r.date_report)
                .ToListAsync();
        }

        public async Task<ReportSpecialist> CreateReportAsync(ReportSpecialist report123)
        {
            try
            {

            report123.StatusId = 4; // Set to "Pending" status
                report123.date_report = DateTime.Now;
            await _context.Reports.AddAsync(report123);
            await _context.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw;
            }
            return report123;


            //report.Date = DateTime.Now;
        }

        public async Task<bool> UpdateReportStatusAsync(int reportId, string newStatus)
        {
            var reportToUpdate = await _context.Reports
                .FirstOrDefaultAsync(r => r.Id == reportId);

            if (reportToUpdate == null)
            {
                return false; // Not found
            }

            // Map status string to appropriate StatusId based on your data table
            // ID 1: Active (for Accepted reports)
            // ID 2: Inactive (for Declined reports) 
            // ID 4: Pending (for new reports)
            switch (newStatus.ToLower())
            {
                case "accepted":
                    reportToUpdate.StatusId = 1; // Active
                    break;
                case "declined":
                    reportToUpdate.StatusId = 2; // Inactive
                    break;
                case "pending":
                    reportToUpdate.StatusId = 4; // Pending
                    break;
                default:
                    return false; // Invalid status
            }

            await _context.SaveChangesAsync();

            // TODO: If newStatus is "Accepted", this is where you would add logic
            // to trigger an email or notification to the parent.

            return true; // Success
        }
    }
}
