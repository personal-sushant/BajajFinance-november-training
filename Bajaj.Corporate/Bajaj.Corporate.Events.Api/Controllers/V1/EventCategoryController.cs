using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class EventCategoryController : ControllerBase
{
    private readonly EventCategoryService _eventCategoryService;

    public EventCategoryController(EventCategoryService eventCategoryService)
    {
        _eventCategoryService = eventCategoryService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventCategory>>> GetAllEventCategories()
    {
        return Ok(await _eventCategoryService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventCategory>> GetEventCategoryDetails(int id)
    {
        var category = await _eventCategoryService.GetByIdAsync(id);
        return category is null
            ? NotFound($"Event category with id {id} was not found.")
            : Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult<EventCategory>> AddEventCategory(
        [FromBody] EventCategory category)
    {
        var savedCategory = await _eventCategoryService.AddAsync(category);
        return CreatedAtAction(
            nameof(GetEventCategoryDetails),
            new { id = savedCategory.Id, version = "1.0" },
            savedCategory);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EventCategory>> UpdateEventCategory(
        int id,
        [FromBody] EventCategory category)
    {
        var updatedCategory = await _eventCategoryService.UpdateAsync(id, category);
        return updatedCategory is null
            ? NotFound($"Event category with id {id} was not found.")
            : Ok(updatedCategory);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEventCategory(int id)
    {
        return await _eventCategoryService.DeleteAsync(id)
            ? NoContent()
            : NotFound($"Event category with id {id} was not found.");
    }
}
