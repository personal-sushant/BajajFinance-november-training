using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class DepartmentController : ControllerBase
{
    private readonly DepartmentService _departmentService;

    public DepartmentController(DepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Department>>> GetAllDepartments()
    {
        return Ok(await _departmentService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Department>> GetDepartmentDetails(int id)
    {
        var department = await _departmentService.GetByIdAsync(id);
        return department is null
            ? NotFound($"Department with id {id} was not found.")
            : Ok(department);
    }

    [HttpPost]
    public async Task<ActionResult<Department>> AddDepartment([FromBody] Department department)
    {
        var savedDepartment = await _departmentService.AddAsync(department);
        return CreatedAtAction(
            nameof(GetDepartmentDetails),
            new { id = savedDepartment.Id, version = "1.0" },
            savedDepartment);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Department>> UpdateDepartment(
        int id,
        [FromBody] Department department)
    {
        var updatedDepartment = await _departmentService.UpdateAsync(id, department);
        return updatedDepartment is null
            ? NotFound($"Department with id {id} was not found.")
            : Ok(updatedDepartment);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        return await _departmentService.DeleteAsync(id)
            ? NoContent()
            : NotFound($"Department with id {id} was not found.");
    }
}
