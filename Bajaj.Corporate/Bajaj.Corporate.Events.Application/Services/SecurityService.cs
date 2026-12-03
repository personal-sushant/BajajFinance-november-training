using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class SecurityService(ISecurityRepository _securityRepository)
{
    public async Task<User?> AuthenticateCredentials(User user)
    {
        return await _securityRepository.AuthenticateCredentials(user);
    }
}
