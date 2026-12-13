using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.DTOs.Requests;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers;

[Route("api/[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Data)
            : Failure(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return result.IsSuccess ? Ok(result.Data) : Failure(result);
    }
}