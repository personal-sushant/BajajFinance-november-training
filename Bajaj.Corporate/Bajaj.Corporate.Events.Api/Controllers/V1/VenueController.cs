using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class VenueController : ControllerBase
{
    private readonly VenueService _venueService;

    public VenueController(VenueService venueService)
    {
        _venueService = venueService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Venue>>> GetAllVenues()
    {
        return Ok(await _venueService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Venue>> GetVenueDetails(int id)
    {
        var venue = await _venueService.GetByIdAsync(id);
        return venue is null
            ? NotFound($"Venue with id {id} was not found.")
            : Ok(venue);
    }

    [HttpPost]
    public async Task<ActionResult<Venue>> AddVenue([FromBody] Venue venue)
    {
        var savedVenue = await _venueService.AddAsync(venue);
        return CreatedAtAction(
            nameof(GetVenueDetails),
            new { id = savedVenue.Id, version = "1.0" },
            savedVenue);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Venue>> UpdateVenue(int id, [FromBody] Venue venue)
    {
        var updatedVenue = await _venueService.UpdateAsync(id, venue);
        return updatedVenue is null
            ? NotFound($"Venue with id {id} was not found.")
            : Ok(updatedVenue);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteVenue(int id)
    {
        return await _venueService.DeleteAsync(id)
            ? NoContent()
            : NotFound($"Venue with id {id} was not found.");
    }
}
