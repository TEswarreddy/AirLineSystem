using Microsoft.AspNetCore.Mvc;
using AirLine.Application.DTOs;
using AirLine.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using AirLine.Application.Exceptions;
namespace AirLine.API.Controller
{
    [ApiController]
    [Route("api/user")]
    public class UserProfileController : ControllerBase
    {
        private readonly IUserProfileService _userProfileService;

        public UserProfileController(IUserProfileService userProfileService)
        {
            _userProfileService=userProfileService;
        }

        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                throw new UnauthorizedException("User identifier claim is missing.");

            if (!Guid.TryParse(userIdClaim.Value, out var userId))
                throw new UnauthorizedException("Invalid user identifier format.");

            await _userProfileService.UpdateProfileAsync(userId, dto);

            return Ok("Profile updated successfully");
        }
        
    }
}