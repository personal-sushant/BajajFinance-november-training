using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class EmployeeController : ControllerBase
{
    private readonly EmployeeService _employeeService;

    public EmployeeController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Employee>>> GetAllEmployees()
    {
        return Ok(await _employeeService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Employee>> GetEmployeeDetails(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        return employee is null
            ? NotFound($"Employee with id {id} was not found.")
            : Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult<Employee>> AddEmployee([FromBody] Employee employee)
    {
        var savedEmployee = await _employeeService.AddAsync(employee);
        return CreatedAtAction(
            nameof(GetEmployeeDetails),
            new { id = savedEmployee.Id, version = "1.0" },
            savedEmployee);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Employee>> UpdateEmployee(
        int id,
        [FromBody] Employee employee)
    {
        var updatedEmployee = await _employeeService.UpdateAsync(id, employee);
        return updatedEmployee is null
            ? NotFound($"Employee with id {id} was not found.")
            : Ok(updatedEmployee);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        return await _employeeService.DeleteAsync(id)
            ? NoContent()
            : NotFound($"Employee with id {id} was not found.");
    }
}
