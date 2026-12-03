using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class EventSessionController : ControllerBase
{
    private readonly EventSessionService _sessionService;

    public EventSessionController(EventSessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventSession>>> GetAllSessions()
    {
        return Ok(await _sessionService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventSession>> GetSessionDetails(int id)
    {
        var session = await _sessionService.GetByIdAsync(id);
        return session is null
            ? NotFound($"Event session with id {id} was not found.")
            : Ok(session);
    }

    [HttpPost]
    public async Task<ActionResult<EventSession>> AddSession([FromBody] EventSession session)
    {
        var savedSession = await _sessionService.AddAsync(session);
        return CreatedAtAction(
            nameof(GetSessionDetails),
            new { id = savedSession.Id, version = "1.0" },
            savedSession);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventSession>> UpdateSession(
        int id,
        [FromBody] EventSession session)
    {
        var updatedSession = await _sessionService.UpdateAsync(id, session);
        return updatedSession is null
            ? NotFound($"Event session with id {id} was not found.")
            : Ok(updatedSession);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSession(int id)
    {
        return await _sessionService.DeleteAsync(id)
            ? NoContent()
            : NotFound($"Event session with id {id} was not found.");
    }
}
