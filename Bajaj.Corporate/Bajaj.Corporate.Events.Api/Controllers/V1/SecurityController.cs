using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Application.Services;
using Bajaj.Corporate.Events.Domain;
using Bajaj.Corporate.Events.Domain.VMs;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class SecurityController : ControllerBase
{
    private readonly SecurityService _securityService;
    private readonly ITokentGenerator _tokenGenerator;

    public SecurityController(SecurityService securityService, ITokentGenerator tokenGenerator)
    {
        _securityService = securityService;
        _tokenGenerator = tokenGenerator;
    }

    [HttpPost("authenticate")]
    public async Task<ActionResult<AuthenticateResponse>> Authenticate([FromBody] User credentials)
    {
        var authenticatedUser = await _securityService.AuthenticateCredentials(credentials);

        if (authenticatedUser is null)
        {
            return Unauthorized(new AuthenticateResponse
            {
                IsAuthenticated = false,
                Message = "Invalid email or password."
            });
        }

        return Ok(new AuthenticateResponse
        {
            IsAuthenticated = true,
            UserName = authenticatedUser.Email,
            Role = authenticatedUser.Role?.RoleName ?? string.Empty,
            AuthToken = _tokenGenerator.GenerateToken(authenticatedUser),
            Message = "Authentication successful."
        });
    }
}
