using Microsoft.AspNetCore.Mvc;
using StudentDirectoryApi.Models;

namespace StudentDirectoryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    // Static in-memory storage as required by the assignment.
    private static readonly List<Student> Students =
    [
        new() { Id = 1, Name = "Arun", Department = "Computer Science" },
        new() { Id = 2, Name = "Priya", Department = "Information Technology" },
        new() { Id = 3, Name = "Karthik", Department = "Electronics" }
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll()
    {
        return Ok(Students);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById(int id)
    {
        Student? student = Students.FirstOrDefault(s => s.Id == id);

        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public ActionResult<Student> Create(Student student)
    {
        if (student.Id <= 0 || string.IsNullOrWhiteSpace(student.Name) ||
            string.IsNullOrWhiteSpace(student.Department))
        {
            return BadRequest("Id, Name, and Department are required; Id must be positive.");
        }

        if (Students.Any(s => s.Id == student.Id))
        {
            return Conflict($"A student with ID {student.Id} already exists.");
        }

        Students.Add(student);

        return CreatedAtAction(
            nameof(GetById),
            new { id = student.Id },
            student);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        Student? student = Students.FirstOrDefault(s => s.Id == id);

        if (student is null)
        {
            return NotFound();
        }

        Students.Remove(student);
        return Ok(new { message = $"Student with ID {id} was deleted." });
    }
}
