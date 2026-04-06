
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private static List<Student> students = new List<Student>();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(students);
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
            student.Id = students.Count + 1;
            student.CreatedDate = DateTime.Now;
            students.Add(student);
            return Ok(student);
        }

        [HttpPut]
        public IActionResult Update(Student student)
        {
            var existing = students.FirstOrDefault(x => x.Id == student.Id);
            if (existing == null) return NotFound();

            existing.Name = student.Name;
            existing.Email = student.Email;
            existing.Age = student.Age;
            existing.Course = student.Course;

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(x => x.Id == id);
            if (student == null) return NotFound();

            students.Remove(student);
            return Ok();
        }
    }
}
