using Asp.Versioning;
using Bajaj.Corporate.Events.Application.DTOs.Users;
using Bajaj.Corporate.Events.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetAllUser()
    {
        return Ok(await _userService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponse>> GetUserDetails(int id)
    {
        var user = await _userService.GetByIdAsync(id);
        return user is null ? NotFound($"User with id {id} was not found.") : Ok(user);
    }
    [HttpPost]
    public async Task<ActionResult<UserResponse>> AddUser([FromBody] UserCreateRequest request)
    {
        var user = await _userService.AddAsync(request);
        return CreatedAtAction(nameof(GetUserDetails), new { id = user.UserId, version = "2.0" }, user);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserResponse>> UpdateUser(int id, [FromBody] UserUpdateRequest request)
    {
        var user = await _userService.UpdateAsync(id, request);
        return user is null ? NotFound($"User with id {id} was not found.") : Ok(user);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        return await _userService.DeleteAsync(id)
            ? NoContent()
            : NotFound($"User with id {id} was not found.");
    }
}
