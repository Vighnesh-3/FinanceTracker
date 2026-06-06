using financeTracker.Api.Services;
using FinanceTracker.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
namespace financeTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> registerUserAsync([FromBody] RegisterDto registerDto)
    {
        var result = await _authService.RegisterAsync(registerDto);
        return Ok(result);        
    }

    [HttpPost("login")]
    public async Task<IActionResult> loginUserAsync([FromBody] LoginDto loginDto)
    {
        var result = await _authService.LoginAsync(loginDto);
        return Ok(result);
    }   

}