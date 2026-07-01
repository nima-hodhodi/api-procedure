using Microsoft.AspNetCore.Mvc;
using SqlProcApi.Models;
using SqlProcApi.Services;

namespace SqlProcApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;
    private readonly List<UserConfig> _users;

    public AuthController(IJwtService jwtService, IConfiguration config)
    {
        _jwtService = jwtService;
        _users = config.GetSection("Users").Get<List<UserConfig>>() ?? [];
    }

    /// <summary>دریافت JWT Token</summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _users.FirstOrDefault(u =>
            u.Username == request.Username &&
            u.Password == request.Password);

        if (user is null)
            return Unauthorized(ApiResponse<string>.Fail("نام کاربری یا رمز اشتباه است."));

        var (token, expiresAt) = _jwtService.GenerateToken(user.Username, user.Role);

        return Ok(ApiResponse<LoginResponse>.Ok(new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt
        }));
    }
}
