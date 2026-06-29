using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Revision.API.DTOs;
using Revision.API.Interfaces;

namespace Revision.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            
            var response = await _authService.Login(request);
            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            
            var response = await _authService.Register(request);
            return Ok(response);
           
        }
    }
}
