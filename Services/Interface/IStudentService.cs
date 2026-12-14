using WebApp.Models;

namespace WebApp.Services.Interface
{
    public interface IStudentService
    {
        Task<object> CreateUpdateStudentService(CreateUpdateStudentDetailsDto model);
        Task<object> GetStudentsServiceAsyc(int? id);
        Task<object> AddUpdateStudentGradeService(StudentGradesDto model);
        Task<object> StudentGradesByStudentIdService(int? studentId);
        Task<object> StudentRegistrationService(StudentLogin mode);
        Task<object> StudentLoginService(StudentLogin model);
    }
}
