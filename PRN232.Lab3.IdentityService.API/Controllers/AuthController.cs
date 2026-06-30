using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PRN232.Lab3.IdentityService.Services.Interfaces;
using PRN232.Lab3.IdentityService.Services.Models.Request;
using PRN232.Lab3.IdentityService.Services.Models.Response;
using PRN232.Lab3.Common.Models;
using System.Security.Claims;

namespace PRN232.Lab3.IdentityService.API.Controllers
{
    /// <summary>Authentication endpoints.</summary>
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/auth")]
    [Route("api/auth")]
    [ApiController]
    [Produces("application/json", "application/xml")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>Login with username and password to receive JWT access token and refresh token.</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (result == null)
                return Unauthorized(new ApiResponse<object> { Success = false, Message = "Invalid username or password" });

            return Ok(new ApiResponse<AuthResponse> { Success = true, Message = "Login successful", Data = result });
        }

        /// <summary>Refresh an expired access token using a valid refresh token.</summary>
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<AuthResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var result = await _authService.RefreshTokenAsync(request);
            if (result == null)
                return Unauthorized(new ApiResponse<object> { Success = false, Message = "Invalid or expired refresh token" });

            return Ok(new ApiResponse<AuthResponse> { Success = true, Message = "Token refreshed successfully", Data = result });
        }

        /// <summary>Get current authenticated user info from JWT claims.</summary>
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Me()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
            var username = User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.UniqueName)
                        ?? User.Identity?.Name;
            var role = User.FindFirstValue(ClaimTypes.Role);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Current user info",
                Data = new { UserId = userId, Username = username, Role = role }
            });
        }
    }
}
