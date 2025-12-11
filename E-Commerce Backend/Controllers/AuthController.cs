using E_Commerce_Backend.AppDbContext;
using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.Models;
using E_Commerce_Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace E_Commerce_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly dbcontext _context;
        private readonly EmailService _emailService;
    public AuthController(dbcontext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            string otp = OtpGenerator.GenerateOtp();

            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserEmailAddress == dto.Email.Trim());
                if (user != null)
                {
                    var userOtp = new UserOtp
                    {
                        UserId = user.UserId,
                        Otp = otp,
                        ExpireAt = DateTime.Now.AddSeconds(30),
                        IsUsed = false
                    };

                    _context.UserOtps.Add(userOtp);
                    await _context.SaveChangesAsync();
                }
                await _emailService.SendOtpAsync(dto.Email.Trim(), otp);
            }
            catch
            {
                
            }

            return Ok(new
            {
                Message = "OTP sent successfully to email"
            });
        }

        // Verify OTP
        [HttpPost("VerifyOtp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserEmailAddress == dto.Email.Trim());
            if (user == null) return BadRequest("User not found");

            var validOtp = await _context.UserOtps
                .Where(x => x.UserId == user.UserId && x.Otp == dto.Otp && !x.IsUsed && x.ExpireAt > DateTime.Now)
                .FirstOrDefaultAsync();

            if (validOtp == null)
                return BadRequest("Invalid or expired OTP");

            validOtp.IsUsed = true;
            await _context.SaveChangesAsync();

            return Ok("OTP verified");
        }

        // Reset Password
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserEmailAddress == dto.Email.Trim());
            if (user == null) return BadRequest("User not found");

            user.UserPassword = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();

            return Ok("Password reset successfully");
        }
    }
}
