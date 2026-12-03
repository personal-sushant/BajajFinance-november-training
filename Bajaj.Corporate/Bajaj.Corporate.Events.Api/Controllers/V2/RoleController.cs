using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class RoleController : ControllerBase
{
    private readonly RoleService _roleService;

    public RoleController(RoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Role>>> GetAllRoles()
    {
        return Ok(await _roleService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Role>> GetRoleDetails(int id)
    {
        var role = await _roleService.GetByIdAsync(id);
        return role is null ? NotFound($"Role with id {id} was not found.") : Ok(role);
    }
    [HttpPost]
    public async Task<ActionResult<Role>> AddRole([FromBody] Role role)
    {
        await _roleService.AddAsync(role);
        return CreatedAtAction(nameof(GetRoleDetails), new { id = role.RoleId, version = "2.0" }, role);
    }
}
