using Luxembourg.Auth.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Luxembourg.Auth.Data;

/// <summary>
/// Shared database context for the Luxembourg.lu ecosystem.
/// All services share the same user database for single sign-on.
/// </summary>
public class LuxDbContext : IdentityDbContext<LuxUser>
{
    public LuxDbContext(DbContextOptions<LuxDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<LuxUser>(entity =>
        {
            entity.Property(e => e.DisplayName).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.PreferredLanguage).HasMaxLength(5).HasDefaultValue("en");
        });
    }
}
