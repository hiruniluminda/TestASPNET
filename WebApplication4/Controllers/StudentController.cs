using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.Model;
using WebApplication4.Services;

namespace WebApplication4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService studentService;
        public StudentController(IStudentService studentService) {
            this.studentService = studentService;
        }
        [HttpGet]
        public async Task<IActionResult> getAllData()
        {
            var data = await studentService.GetAllStudents();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> getDataById(int id)
        {
            var data = await studentService.GetStudentById(id);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> createStudent(Student student)
        {
            var create = await studentService.CreateStudent(student);
            return Ok(create);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> updateStudent(int id, Student student)
        {
            var update = await studentService.UpdateStudent(id, student);
            return Ok(update);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteData(int id)
        {
            var delete = await studentService.DeleteStudent(id);
            return Ok(delete);
        }
    }
}
