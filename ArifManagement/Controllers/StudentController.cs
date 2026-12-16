using ArifManagement.Dtos;
using ArifManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArifManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class StudentController(IStudentService students) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await students.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var student = await students.GetByIdAsync(id, cancellationToken);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public async Task<ActionResult<StudentDto>> Create(
        CreateStudentDto request,
        CancellationToken cancellationToken)
    {
        var student = await students.CreateAsync(request, cancellationToken);
        if (student is null)
        {
            return Conflict(new { message = "A student with this email already exists." });
        }

        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateStudentDto request,
        CancellationToken cancellationToken)
    {
        var result = await students.UpdateAsync(id, request, cancellationToken);
        return result switch
        {
            StudentUpdateResult.Updated => NoContent(),
            StudentUpdateResult.NotFound => NotFound(),
            StudentUpdateResult.EmailAlreadyExists => Conflict(new { message = "A student with this email already exists." }),
            _ => throw new InvalidOperationException($"Unexpected student update result: {result}.")
        };
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
        await students.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
}
