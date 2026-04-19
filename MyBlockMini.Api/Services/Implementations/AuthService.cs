using MyBlockMini.Api.Data;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly AppDataStore _dataStore;

        public AuthService(AppDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public LoginResponseDto? Login(LoginRequestDto request)
        {
            var user = _dataStore.Users.FirstOrDefault(u =>
                u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase) &&
                u.Role.Equals(request.Role, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                return null;
            }

            return new LoginResponseDto
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };
        }
    }
}