using Digital_Banking_System.Data;
using Digital_Banking_System.Dto;
using Digital_Banking_System.Extensions;
using Digital_Banking_System.Models;
using Digital_Banking_System.Services;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Digital_Banking_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService, IRefreshTokenService refreshTokenService,
        IValidator<UserRequestDto> validator) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<UserResponseDto>> Register(UserRequestDto request)
        {
            var resultvalid = await validator.ValidateAsync(request);

            if (!resultvalid.IsValid)
                return BadRequest(resultvalid.Errors);
            var user = await authService.Register(request);
            if (user is null) return BadRequest("username or email already exist");
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Gmail = user.Gmail
            };
            
        }
        [HttpPost("login")]
        public async Task<ActionResult<TokenResponseDto>> Login(UserRequestDto request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            var resault = await authService.Login(request, ipAddress);
            if(resault is null) return BadRequest("username or password is wrong");
            return Ok(resault);

        }
        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var resualt = await refreshTokenService.RefreshTokenAsync(request);
            if (resualt is null) return Unauthorized("you are not authorized");
            return Ok(resualt);
        }
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(LogoutRequestDto request) 
        {
            int userId = User.GetUserId();
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var result = await authService.Logout(request,userId,ipAddress);
            if (result == false) return BadRequest("Invalid refresh token.");
            return Ok("Logged out successfully.");
        }

    }
}
