using Revision.API.DTOs;

namespace Revision.API.Interfaces
{
    public interface IAuthService
    {
        public Task<AuthResponseDto> Login(LoginRequestDto request);
        public Task<AuthResponseDto> Register(RegisterRequestDto request);
    }
}
