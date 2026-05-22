using API.Services;
using Azure.Core;
using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUser _user;
        private readonly TokenService _tokenService;
        private readonly IRefreshtoken _refreshToken;
        public AuthController(IUser user, TokenService tokenService, IRefreshtoken refreshtoken)
        {
            _tokenService = tokenService;
            _refreshToken = refreshtoken;
            _user = user;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UsersDto request)
        {
            var result = await _user.RegisterAsync(request);

            if (!result.Success)
            {
                return BadRequest(result.Errors);
            }
            return Ok("Register success");
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UsersDto request)
        {
            var result = await _user.LoginAsync(request);

            if (!result.Success)
            {
                return Unauthorized(result.Errors);
            }
            var data = await GetClaimsAsync(request.Email);
            var claims = data.Item1;
            UsersDto users = data.Item2;
                var accessToken = _tokenService.GenerateAccessToken(claims);
            var refreshToken = _tokenService.GenerateRefreshToken();

            var storedToken = new RefreshTokensDto
            {
                Token = refreshToken,
                UserId = users.Id,
                Expires = DateTime.UtcNow.AddDays(7),
                CurrentStatu = 1
            };

             _refreshToken.Refresh(storedToken);

            Response.Cookies.Append("RefreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,  // تصحيح: false للتطوير المحلي
                SameSite = SameSiteMode.Lax,  // إضافة SameSite لتحسين التوافق
                Expires = storedToken.Expires,
                Path = "/"  // تحديد المسار
            });

            return Ok(new { accessToken, refreshToken });
        }

        [HttpPost("refresh-access-token")]
        public async Task<IActionResult> RefreshAccessToken()
        {
            if (!Request.Cookies.TryGetValue("RefreshToken", out var refreshToken))
            {
                return Unauthorized("no Refresh Token Found");
            }
            var storedToken = await _refreshToken.GetByToken(refreshToken);

            if (storedToken == null || storedToken.CurrentStatu == 0)
            {
                return Unauthorized("no refresh token  or expired");
            }

           // var user = _user.GetUserByIdAsync(storedToken.UserId);

            var data = await GetClaimsAsync(storedToken.UserId);
            var claims = data.Item1;
            var newAccessToken = _tokenService.GenerateAccessToken(claims);

            return Ok(new { newAccessToken });

        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            if (!Request.Cookies.TryGetValue("RefreshToken", out var refreshToken))
            {
                return Unauthorized("no Refresh Token Found");
            }
            var storedToken = await _refreshToken.GetByToken(refreshToken);

            if (storedToken == null || storedToken.CurrentStatu == 0)
            {
                return Unauthorized("no refresh token  or expired");
            }

            var newRefreshToken = _tokenService.GenerateRefreshToken();

            var newrefreshTokensDto = new RefreshTokensDto
            {
                Token = newRefreshToken,
                UserId = storedToken.UserId,
                Expires = DateTime.UtcNow.AddDays(7),
                CurrentStatu = 1
            };

            _refreshToken.Refresh(newrefreshTokensDto);

            Response.Cookies.Append("RefreshToken", newRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,  // تصحيح: false للتطوير المحلي
                SameSite = SameSiteMode.Lax,  // إضافة SameSite لتحسين التوافق
                Expires = storedToken.Expires,
                Path = "/"  // تحديد المسار
            });

            return Ok(new { refreshToken });
        }

        private async Task<(Claim[],  UsersDto)> GetClaimsAsync(string email)
        {
            var user = await _user.GetUserByEmailAsync(email);
            var claims = new[]
            {
                new Claim (ClaimTypes.Name , user.Email),
                new Claim (ClaimTypes.Role , "user")
            };


            return (claims , user);
        }
        private async Task<(Claim[], UsersDto)> GetClaimsAsync(Guid id)
        {
            var user = await _user.GetUserByIdAsync(id);

            var claims = new[]
            {
                new Claim (ClaimTypes.Name , user.Email),
                new Claim (ClaimTypes.Role , "user")
            };

            return (claims, user);
        }

        [HttpPost("LogOut")]
        public async Task<IActionResult> LogOut()
        {
            await _user.LogOut();

            return Ok();
        }
    }
}
