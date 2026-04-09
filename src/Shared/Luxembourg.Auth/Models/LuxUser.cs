using Microsoft.AspNetCore.Identity;

namespace Luxembourg.Auth.Models;

/// <summary>
/// Shared user entity across all Luxembourg.lu services.
/// Extends ASP.NET Identity for authentication.
/// </summary>
public class LuxUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? AvatarUrl { get; set; }
    public string? City { get; set; }
    public string PreferredLanguage { get; set; } = "en";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
}
