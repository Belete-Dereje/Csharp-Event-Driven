
using Microsoft.AspNetCore.Mvc;
using MyApp.BusinessApi.DTOs;
using MyApp.BusinessApi.Interfaces;

namespace MyApp.BusinessApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<AuthResponseDto> Register(
        [FromBody] RegisterDto dto)
    {
        return await _userService.RegisterAsync(dto);
    }
}
