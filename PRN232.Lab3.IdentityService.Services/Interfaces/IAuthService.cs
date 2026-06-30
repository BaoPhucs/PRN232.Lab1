using PRN232.Lab3.IdentityService.Services.Models.Request;
using PRN232.Lab3.IdentityService.Services.Models.Response;

namespace PRN232.Lab3.IdentityService.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse?> LoginAsync(LoginRequest request);
        Task<AuthResponse?> RefreshTokenAsync(RefreshTokenRequest request);
    }
}
