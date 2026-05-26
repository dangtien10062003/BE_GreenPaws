using GreenPaws.Business.DTOs.Auth;

namespace GreenPaws.Business.Services;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
}
