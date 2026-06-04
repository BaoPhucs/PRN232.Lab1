using PRN232.Lab2.Services.Models.Request;
using PRN232.Lab2.Services.Models.Response;

namespace PRN232.Lab2.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse?> LoginAsync(LoginRequest request);
        Task<AuthResponse?> RefreshTokenAsync(RefreshTokenRequest request);
    }
}
