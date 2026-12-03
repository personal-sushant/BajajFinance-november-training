using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class SecurityDbContext(DbContextOptions<SecurityDbContext> options) : IdentityDbContext<amazon.mvc.ui.Data.ApplicationUser>(options)
{
}
