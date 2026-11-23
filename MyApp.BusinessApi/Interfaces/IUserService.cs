using MyApp.BusinessApi.DTOs;

namespace MyApp.BusinessApi.Interfaces;

public interface IUserService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
}
