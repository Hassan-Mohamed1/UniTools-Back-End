using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.Models;
using E_Commerce_Backend.Services.UserRepository;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepo _repo;
        private readonly TokenService _tokenService;

        public UserController(IUserRepo repo, TokenService tokenService)
        {
            _repo = repo;
            _tokenService = tokenService;
        }

        // REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid data");

            var existingUser = await _repo.GetByEmail(dto.UserEmailAddress);
            if (existingUser != null)
                return BadRequest("Email already exists");

            var user = await _repo.Register(dto);
            return Ok(new { Message = "User Registered Successfully", userId = user.UserId });
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _repo.Login(dto.UserEmailAddress, dto.UserPassword);
            if (user == null)
                return Unauthorized(new { Message = "Invalid credentials" });

            var accessExpire = DateTime.UtcNow.AddMinutes(60);
            var accessToken = _tokenService.CreateAccessToken(user.UserId.ToString(), accessExpire);
            var refreshExpire = DateTime.UtcNow.AddDays(7);
            var refreshToken = _tokenService.CreateRefreshToken();
            await _repo.AddRefreshToken(user.UserId, new RefreshToken
            {
                Token = refreshToken,
                Expires = refreshExpire
            });

            return Ok(new
            {
                AccessToken = accessToken,
                AccessTokenExpire = accessExpire,
                RefreshToken = refreshToken,
                RefreshTokenExpire = refreshExpire,
                User = new returnDataUser
                {
                    PhoneNumber = user.PhoneNumber,
                    UserEmailAddress = user.UserEmailAddress,
                    UserName = user.UserName,
                    UserId = user.UserId,
                }
            });
        }


        // REFRESH TOKEN
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto dto)
        {
            var user = await _repo.GetByRefreshToken(dto.RefreshToken);
            if (user == null)
                return Unauthorized("Invalid refresh token");

            var oldToken = user.RefreshTokens.FirstOrDefault(t => t.Token == dto.RefreshToken);
            if (oldToken == null || oldToken.IsExpired)
                return Unauthorized("Refresh token expired");

            var accessExpire = DateTime.UtcNow.AddMinutes(60);
            var newAccessToken = _tokenService.CreateAccessToken(user.UserId.ToString(), accessExpire);

            var refreshExpire = DateTime.UtcNow.AddDays(7);
            var newRefreshToken = _tokenService.CreateRefreshToken();

            oldToken.Token = newRefreshToken;
            oldToken.Expires = refreshExpire;
            await _repo.UpdateRefreshToken(oldToken);

            return Ok(new
            {
                AccessToken = newAccessToken,
                AccessTokenExpire = accessExpire,
                RefreshToken = newRefreshToken,
                RefreshTokenExpire = refreshExpire
            });
        }

    }
}
