using Microsoft.AspNetCore.Mvc;
using AirLine.Application.DTOs;
using AirLine.Application.Interfaces.Services;

namespace AirLine.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RefreshTokenController : ControllerBase
    {
        private readonly IRefreshTokenService _refreshTokenService;

        public RefreshTokenController(IRefreshTokenService refreshTokenService)
        {
            _refreshTokenService=refreshTokenService;
        }
        
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] string refreshToken)
        {
            var result = await _refreshTokenService.RefreshAsync(refreshToken);
            return Ok(result);
        }
    }
}