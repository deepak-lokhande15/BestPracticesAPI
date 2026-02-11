using BestPracticesAPI.Data;
using BestPracticesAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BestPracticesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
        {
            var student = await _context.Students.ToListAsync();
            return Ok(student);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Student>> GetById(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if(student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult<Student>> AddStudent([FromBody] Student s)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _context.Students.AddAsync(s);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = s.Id },s);

        }

        [HttpPut]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Student s)
        {
            if (id != s.Id)
            {
                return BadRequest("ID Missmatch");
            }
            var existingStudent = await _context.Students.FindAsync(id);
            if(existingStudent == null)
            {
                return NotFound();
            }
            existingStudent.Name = s.Name;
            existingStudent.Class = s.Class;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if(student == null)
            {
                return NotFound();
            }
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
