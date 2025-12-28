using V6.Models;

namespace V6.Interfaces
{
    public interface IReportRepository
    {
        Task<IEnumerable<ReportSpecialist>> GetAllReportsAsync();
        Task<ReportSpecialist> CreateReportAsync(ReportSpecialist report);
        Task<bool> UpdateReportStatusAsync(int reportId, string newStatus);
    }
}
