using BackEndBookingCare.DTOs;
using BackEndBookingCare.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using BackEndBookingCare.Models;
using System.Net.WebSockets;
namespace BackEndBookingCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
       
        private readonly IAuthService _authService;
  
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }   

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto.Email, dto.Password);
            if (!result) return BadRequest("Email đã tồn tại");
            return Ok("OTP đã gửi");
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var result = await _authService.VerifyOtpAsync(dto.Email, dto.Otp);
            if (!result) return BadRequest("OTP không hợp lệ");
            return Ok("Xác thực mã OTP thành công");
        }

        [HttpPost("complete-resgiter")]
        public async Task<IActionResult> CompleteRegister([FromBody] CompleteRegisterDto dto)
        {
            var result = await _authService.CompleteRegisterAsync(dto.Email, dto.FullName, dto.BirthOfDate, dto.Gender, dto.Address, dto.PhoneNumber);
 
            if (!result) return BadRequest("Chưa thể hoàn tất đăng kí ");
            return Ok("Đăng kí thành công");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto);
            if (token == null) return Unauthorized("Email hoặc password sai");
            return Ok(new { token });
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var result = await _authService.RefreshTokenAsync(request);
            if (result == null)
                return Unauthorized("Invalid refresh token");
            return Ok(result);
        }
    
    }
}
