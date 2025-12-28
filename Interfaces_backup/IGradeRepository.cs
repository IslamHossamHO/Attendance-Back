using V6.DTOs;

namespace V6.Interfaces
{
    public interface IGradeRepository
    {
        Task<List<StudentProfileDto>> GetStudentsByGradeClassSessionAsync(string gradeName, string className, int sessionName);
    }
}
