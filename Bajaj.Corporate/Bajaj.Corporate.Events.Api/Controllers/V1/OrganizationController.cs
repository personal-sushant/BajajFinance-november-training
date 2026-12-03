using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class OrganizationController : ControllerBase
{
    private readonly OrganizationService _organizationService;

    public OrganizationController(OrganizationService organizationService)
    {
        _organizationService = organizationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Organization>>> GetAllOrganizations()
    {
        return Ok(await _organizationService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Organization>> GetOrganizationDetails(int id)
    {
        var organization = await _organizationService.GetByIdAsync(id);
        return organization is null
            ? NotFound($"Organization with id {id} was not found.")
            : Ok(organization);
    }

    [HttpPost]
    public async Task<ActionResult<Organization>> AddOrganization([FromBody] Organization organization)
    {
        var savedOrganization = await _organizationService.AddAsync(organization);
        return CreatedAtAction(
            nameof(GetOrganizationDetails),
            new { id = savedOrganization.Id, version = "1.0" },
            savedOrganization);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Organization>> UpdateOrganization(
        int id,
        [FromBody] Organization organization)
    {
        var updatedOrganization = await _organizationService.UpdateAsync(id, organization);
        return updatedOrganization is null
            ? NotFound($"Organization with id {id} was not found.")
            : Ok(updatedOrganization);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteOrganization(int id)
    {
        return await _organizationService.DeleteAsync(id)
            ? NoContent()
            : NotFound($"Organization with id {id} was not found.");
    }
}
