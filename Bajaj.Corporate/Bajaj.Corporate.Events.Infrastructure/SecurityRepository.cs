using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Dal;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure;


public class SecurityRepository : ISecurityRepository
{
    private readonly BajajEventDbContext _dbContext;

    public SecurityRepository(BajajEventDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> AuthenticateCredentials(User user)
    {
        if (user is null || string.IsNullOrWhiteSpace(user.Email) ||
            string.IsNullOrWhiteSpace(user.Password))
        {
            return null;
        }

        var storedUser = await _dbContext.Users
            .AsNoTracking()
            .Include(existingUser => existingUser.Role)
            .SingleOrDefaultAsync(existingUser => existingUser.Email == user.Email);

        if (storedUser is null || string.IsNullOrWhiteSpace(storedUser.Password))
        {
            return null;
        }

        if (!BCrypt.Net.BCrypt.Verify(user.Password, storedUser.Password))
        {
            return null;
        }

        // Never return the password hash to callers.
        storedUser.Password = string.Empty;
        return storedUser;
    }
}

