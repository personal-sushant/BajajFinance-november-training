using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Contracts;

public interface ITokentGenerator
{

    string GenerateToken(User user);
}
