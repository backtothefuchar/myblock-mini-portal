using MyBlockMini.Api.DTOs;

namespace MyBlockMini.Api.Services.Interfaces
{
    public interface IAuthService
    {
        LoginResponseDto? Login(LoginRequestDto request);
    }
}