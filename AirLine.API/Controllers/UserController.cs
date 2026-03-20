using Microsoft.AspNetCore.Mvc;
using AirLine.Application.DTOs;
using AirLine.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AirLine.API.Controller
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userservice;

        public UserController(IUserService userservice)
        {
            _userservice = userservice;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            await _userservice.RegisterAsync(dto);
            return Ok(new { message = "User registered successfully" });
        }
        
        
    }
}