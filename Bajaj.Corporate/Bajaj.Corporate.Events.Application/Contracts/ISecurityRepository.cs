using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contracts;

public interface ISecurityRepository
{

    public Task<User?> AuthenticateCredentials(User user);
}