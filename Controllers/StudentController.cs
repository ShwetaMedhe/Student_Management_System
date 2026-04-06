using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;
using StudentAPI.Services;

namespace StudentAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentController : ControllerBase
{
    private readonly StudentService _service;

    public StudentController(StudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetStudents());
    }

    [HttpPost]
    public async Task<IActionResult> Add(Student s)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _service.AddStudent(s);
        return Ok(s);
    }

    [HttpPut]
    public async Task<IActionResult> Update(Student s)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        await _service.UpdateStudent(s);
        return Ok(s);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteStudent(id);
        return Ok();
    }
}