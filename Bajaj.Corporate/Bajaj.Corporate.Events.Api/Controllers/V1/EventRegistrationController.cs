using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class EventRegistrationController : ControllerBase
{
    private readonly EventRegistrationService _registrationService;

    public EventRegistrationController(EventRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventRegistration>>> GetAllRegistrations()
    {
        return Ok(await _registrationService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventRegistration>> GetRegistrationDetails(int id)
    {
        var registration = await _registrationService.GetByIdAsync(id);
        return registration is null
            ? NotFound($"Event registration with id {id} was not found.")
            : Ok(registration);
    }

    [HttpPost]
    public async Task<ActionResult<EventRegistration>> AddRegistration(
        [FromBody] EventRegistration registration)
    {
        var savedRegistration = await _registrationService.AddAsync(registration);
        return CreatedAtAction(
            nameof(GetRegistrationDetails),
            new { id = savedRegistration.Id, version = "1.0" },
            savedRegistration);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventRegistration>> UpdateRegistration(
        int id,
        [FromBody] EventRegistration registration)
    {
        var updatedRegistration = await _registrationService.UpdateAsync(id, registration);
        return updatedRegistration is null
            ? NotFound($"Event registration with id {id} was not found.")
            : Ok(updatedRegistration);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRegistration(int id)
    {
        return await _registrationService.DeleteAsync(id)
            ? NoContent()
            : NotFound($"Event registration with id {id} was not found.");
    }
}
