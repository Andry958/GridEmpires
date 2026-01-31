using BusinessLogic.Interfaces;
using GridEmpires_Becend.Models;
using Microsoft.AspNetCore.Mvc;

namespace GridEmpires_Becend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<LoginResponseDto>> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            var user = await _userService.RegisterAsync(registerDto.Username, registerDto.Email, registerDto.Password);
            var token = _userService.GenerateJwtToken(user);

            return Ok(new LoginResponseDto
            {
                Token = token,
                UserId = user.Id,
                Username = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        var user = await _userService.LoginAsync(loginDto.Email, loginDto.Password);

        if (user == null)
        {
            return Unauthorized(new { message = "Неправильний email або пароль" });
        }

        var token = _userService.GenerateJwtToken(user);

        return Ok(new LoginResponseDto
        {
            Token = token,
            UserId = user.Id,
            Username = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty
        });
    }
}
