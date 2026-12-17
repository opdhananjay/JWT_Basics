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
        private readonly ILogger<StudentController> _logger;
        public StudentController(IStudentService studentService,ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;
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

        [HttpGet("CheckExceptionMiddlewareEndpoint")]
        public async Task<IActionResult> CheckErrror() 
        {
            _logger.LogInformation("Log Warning by CheckExceptionMiddlewareEndpoint");
            int a = 10;
            int b = 0;
            int c = a / b;
            return Ok();
        }


        [HttpGet("TestLock")]
        public async Task<ActionResult> TestLock()
        {
            // Deadlock Consition happen over here

            object lockA = new object();
            object lockB = new object();

            var t1 = Task.Run(() =>
            {
                lock (lockA)
                {
                    Thread.Sleep(500);
                    lock (lockB) { Console.WriteLine("Task 1 finished"); }
                }
            });

            var t2 = Task.Run(() =>
            {
                lock (lockB)
                {
                    Thread.Sleep(500);
                    lock (lockA) { Console.WriteLine("Task 2 finished"); }
                }
            });

            // Adding this will make your API request hang forever, proving the deadlock
            await Task.WhenAll(t1, t2);

            return Ok();
        }

    }
}
