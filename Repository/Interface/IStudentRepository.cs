using WebApp.Models;

namespace WebApp.Repository.Interface
{
    public interface IStudentRepository
    {
        Task<bool> CreateUpdateStudentRepo(CreateUpdateStudentDetailsDto model);
        Task<List<CreateUpdateStudentDetailsDto>> GetStudentsRepoAsyc(int? id);

        Task<bool> AddUpdateStudentGrade(StudentGradesDto model);
        Task<List<StudentGradesDto>> StudentGradesByStudentIdRepo(int? studentId);
        Task<bool> StudentRegistration(StudentLogin model);
        Task<bool> StudentLogin(StudentLogin model);

    }
}
