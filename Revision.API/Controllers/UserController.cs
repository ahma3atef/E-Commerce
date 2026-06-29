using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Revision.API.DTOs;
using Revision.API.Interfaces;
using System.Security.Claims;

namespace Revision.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        private int GetCurrentUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile() 
        {
            var profile = await _userService.GetProfile(GetCurrentUserId());
            return Ok(profile);
        }

        [Authorize]
        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateProfile(UpdateUserProfileDto profileDto)
        {
            var profile = await _userService.UpdateProfile(GetCurrentUserId(), profileDto);
            return Ok(profile);
        }

        [Authorize]
        [HttpPut("update-password")]
        public async Task<IActionResult> UpdatePassword(UpdateUserPasswordDto passwordDto)
        {
            await _userService.UpdatePassword(GetCurrentUserId(), passwordDto);
            return Ok();
        }
    }
}
