using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TempPractice.Data;
using TempPractice.Model;

namespace TempPractice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(TempPracticeRunContext context) : ControllerBase
    {

        private readonly TempPracticeRunContext _context = context;

        [HttpGet]
        public async Task<ActionResult<Student>> GetAllStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student is null)
                return NoContent();
            return Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult<Student>> AddStudent(Student newStudent)
        {
            if (newStudent is null)
                return BadRequest();
            _context.Students.Add(newStudent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Student>> UpdateStudent(int id, Student updatedStudent)
        {
            if (updatedStudent is null)
                return BadRequest();

            var student = await _context.Students.FindAsync(id);
            if (student is null)
                return NotFound();
            student.Name = updatedStudent.Name;
            student.Age = updatedStudent.Age;
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Student>> DeleteStudent(int id)
        {
            var student = _context.Students.FirstOrDefault(s => s.Id == id);
            if (student is null)
                return NotFound();
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
