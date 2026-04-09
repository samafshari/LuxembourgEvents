using Luxembourg.Auth.Models;
using Microsoft.AspNetCore.Identity;

namespace Luxembourg.Auth.Services;

/// <summary>
/// Shared authentication service for all Luxembourg.lu services.
/// Handles registration, login, and profile management.
/// </summary>
public class AuthService
{
    private readonly UserManager<LuxUser> _userManager;
    private readonly SignInManager<LuxUser> _signInManager;

    public AuthService(UserManager<LuxUser> userManager, SignInManager<LuxUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<(bool Success, string[] Errors)> RegisterAsync(string email, string password, string displayName)
    {
        var user = new LuxUser
        {
            UserName = email,
            Email = email,
            DisplayName = displayName,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);
        return (result.Succeeded, result.Errors.Select(e => e.Description).ToArray());
    }

    public async Task<bool> LoginAsync(string email, string password, bool rememberMe = false)
    {
        var result = await _signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                user.LastLoginAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
            }
        }

        return result.Succeeded;
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    public async Task<LuxUser?> GetUserAsync(string userId)
    {
        return await _userManager.FindByIdAsync(userId);
    }

    public async Task<bool> UpdateProfileAsync(string userId, string? displayName, string? city, string? language)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        if (displayName != null) user.DisplayName = displayName;
        if (city != null) user.City = city;
        if (language != null) user.PreferredLanguage = language;

        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }
}
