using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class EventController : ControllerBase
{
    private readonly EventService _eventService;

    public EventController(EventService eventService)
    {
        _eventService = eventService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Event>>> GetAllEvents()
    {
        return Ok(await _eventService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Event>> GetEventDetails(int id)
    {
        var eventEntity = await _eventService.GetByIdAsync(id);
        return eventEntity is null
            ? NotFound($"Event with id {id} was not found.")
            : Ok(eventEntity);
    }

    [HttpPost]
    public async Task<ActionResult<Event>> AddEvent([FromBody] Event eventEntity)
    {
        var savedEvent = await _eventService.AddAsync(eventEntity);
        return CreatedAtAction(
            nameof(GetEventDetails),
            new { id = savedEvent.Id, version = "1.0" },
            savedEvent);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Event>> UpdateEvent(int id, [FromBody] Event eventEntity)
    {
        var updatedEvent = await _eventService.UpdateAsync(id, eventEntity);
        return updatedEvent is null
            ? NotFound($"Event with id {id} was not found.")
            : Ok(updatedEvent);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        return await _eventService.DeleteAsync(id)
            ? NoContent()
            : NotFound($"Event with id {id} was not found.");
    }
}
