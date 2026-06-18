using AspCoreWebAPICRUD.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspCoreWebAPICRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAPIController : ControllerBase
    {
        private readonly StudentDbContext context;

        public StudentAPIController(StudentDbContext context)
        {
            this.context=context;
        }
        [HttpGet]
        public async Task<IActionResult>GetStudents()
        {

            var data = await context.Students.ToListAsync();
            return Ok(data);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult>GetStudentsById(int id)
        {
            var student = await context.Students.FindAsync(id);
            if(student== null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        [HttpPost]
        public async Task<IActionResult> AddStudents(Student std)
        {
            await context.Students.AddAsync(std);
            await context.SaveChangesAsync();
            return Ok(std);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudents(int id,Student std)
        {
            var student = await context.Students.FindAsync(id);
            if (student==null)
            {
                return BadRequest();
            }

            student.StudentName = std.StudentName;
            student.Age = std.Age;

            await context.SaveChangesAsync();

            return Ok(student);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
          var std = await context.Students.FindAsync(id);
            if (std==null)
            {
                return NotFound();
            }
             context.Students.Remove(std);
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}

