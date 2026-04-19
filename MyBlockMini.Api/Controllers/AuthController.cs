using Microsoft.AspNetCore.Mvc;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public ActionResult<LoginResponseDto> Login(LoginRequestDto request)
        {
            var result = _authService.Login(request);

            if (result == null)
            {
                return Unauthorized("Invalid email or role.");
            }

            return Ok(result);
        }
    }
}