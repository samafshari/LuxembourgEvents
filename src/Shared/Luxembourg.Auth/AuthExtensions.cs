using Luxembourg.Auth.Data;
using Luxembourg.Auth.Models;
using Luxembourg.Auth.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Luxembourg.Auth;

/// <summary>
/// Extension methods to wire up Luxembourg.lu shared auth into any service.
/// Call builder.Services.AddLuxembourgAuth() in Program.cs.
/// </summary>
public static class AuthExtensions
{
    public static IServiceCollection AddLuxembourgAuth(this IServiceCollection services, string? connectionString = null)
    {
        services.AddDbContext<LuxDbContext>(options =>
        {
            if (!string.IsNullOrEmpty(connectionString))
                options.UseSqlite(connectionString);
            else
                options.UseSqlite("Data Source=luxembourg.db");
        });

        services.AddIdentity<LuxUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<LuxDbContext>()
        .AddDefaultTokenProviders();

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = ".Luxembourg.Auth";
            options.Cookie.Domain = ".lu"; // Shared across *.lu domains
            options.LoginPath = "/account/login";
            options.LogoutPath = "/account/logout";
            options.ExpireTimeSpan = TimeSpan.FromDays(30);
            options.SlidingExpiration = true;
        });

        services.AddScoped<AuthService>();

        return services;
    }
}
