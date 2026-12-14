using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using TaskFlow.Aplication.DTOs.Auth;
using TaskFlow.Aplication.Interfaces;
using TaskFlow.Infrastructure.Identity;

namespace TaskFlow.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password
        );

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(error => error.Description);

            return (false, errors);
        }

        return (true,  Enumerable.Empty<string>());
    }
}