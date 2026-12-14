using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Services.Interface;

namespace WebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpPost("CreateUpdateStudent")]
        public async Task<IActionResult> CreateUpdateStudent(CreateUpdateStudentDetailsDto model)
        {
            var result = await _studentService.CreateUpdateStudentService(model);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetStudentDetails/{id?}")]
        public async Task<IActionResult> GetStudentDetails([FromRoute] int? id)
        {
            var result = await _studentService.GetStudentsServiceAsyc(id);
            return Ok(result);
        }

        [HttpPost("AddUpdateStudentGrade")]
        public async Task<IActionResult> AddUpdateStudentGrade(StudentGradesDto model)
        {
            var result = await _studentService.AddUpdateStudentGradeService(model);
            return Ok(result);
        }

        [HttpGet("GetSudentGradeDetailsByStudent/{studentId?}")]
        public async Task<IActionResult> GetSudentGradeDetailsByStudent(int? studentId)
        {
            var result = await _studentService.StudentGradesByStudentIdService(studentId);
            return Ok(result);
        }

        [HttpPost("StudentRegistration")]
        public async Task<IActionResult> StudentRegistration(StudentLogin model)
        {
            var result = await _studentService.StudentRegistrationService(model);
            return Ok(result);
        }

        [HttpPost("StudentLogin")]
        public async Task<IActionResult> StudentLogin(StudentLogin model)
        {
            var result = await _studentService.StudentLoginService(model);
            return Ok(result);
        }

    }
}
