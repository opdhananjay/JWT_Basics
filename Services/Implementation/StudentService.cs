using WebApp.GeneralServices;
using WebApp.Models;
using WebApp.Repository.Interface;
using WebApp.Services.Interface;

namespace WebApp.Services.Implementation
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly TokenService _tokenService;
        public StudentService(IStudentRepository studentRepository,TokenService tokenService)
        {
            _studentRepository = studentRepository;
            _tokenService = tokenService;

        }

        public async Task<object> CreateUpdateStudentService(CreateUpdateStudentDetailsDto model)
        {
            bool result = await _studentRepository.CreateUpdateStudentRepo(model);

            return new
            {
                Success = result
            };
        }


        public async Task<object> GetStudentsServiceAsyc(int? id)
        {
            var result = await _studentRepository.GetStudentsRepoAsyc(id);

            return new
            {
                Data = result
            };
        }

        public async Task<object> AddUpdateStudentGradeService(StudentGradesDto model)
        {
            bool result = await _studentRepository.AddUpdateStudentGrade(model);

            return new
            {
                Success = result
            };
        }


        public async Task<object> StudentGradesByStudentIdService(int? studentId)
        {
            var result = await _studentRepository.StudentGradesByStudentIdRepo(studentId);

            return new
            {
                Data = result
            };
        }

        public async Task<object> StudentRegistrationService(StudentLogin mode)
        {
            var result = await _studentRepository.StudentRegistration(mode);

            return new
            {
                Success = result
            };
        }

        public async Task<object> StudentLoginService(StudentLogin model)
        {
            bool result = await _studentRepository.StudentLogin(model);

            if (!result)
            {
                return new
                {
                    success = false,
                    message = "Login failed"
                };
            }

            // Generate JWT + Refresh Token : 
            var token = _tokenService.GenerateToken(model.EmailId);

            return new
            {
                success = true,
                message = "Login successful",
                Data = new
                {
                    token = token
                }
            };

        }






    }

}
