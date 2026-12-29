using TaskFlow.Aplication.DTOs.Auth;

namespace TaskFlow.Aplication.Interfaces;

public interface IAuthService
{
    Task<(bool Succeeded, IEnumerable<string> Errors)> RegisterAsync(RegisterRequest request);

    Task<LoginResponse?> LoginAsync(LoginRequest request);
}