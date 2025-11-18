using Azure.Core;
using BackEndBookingCare.Data;
using BackEndBookingCare.DTOs;
using BackEndBookingCare.Models;
using BackEndBookingCare.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace BackEndBookingCare.Services
{
    public class AuthService : IAuthService
    {
        private readonly OtpService _otpService;
        private readonly IEmailService _emailService;
        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly TokenService _tokenService;
 
        public AuthService(IEmailService emailService, AppDbContext context, OtpService otpService, UserManager<AppUser> userManager, TokenService tokenService)
        {
            _emailService = emailService;
            _context = context;
            _otpService = otpService;
            _userManager = userManager;
            _tokenService = tokenService;
        }

        // Bước 1: Đăng ký, gửi OTP
        public async Task<bool> RegisterAsync(string email, string password)
        {
            // Kiểm tra email đã tồn tại chưa
            if (await _context.Users.AnyAsync(u => u.Email == email))
                return false;

            // Tạo OTP và lưu cache
            var otp = new Random().Next(100000, 999999).ToString();
            _otpService.setOtp(email, otp);
            Console.WriteLine("Fix OTP " + otp);

            // Gửi OTP qua email
            await _emailService.SendEmailAsync(email, "Xác thực đăng ký", $"Mã OTP của bạn là <b>{otp}</b> , mã có hiệu lực trong 5 phút");

            // Lưu tạm password vào cache/session để dùng ở VerifyOtp
      
            _otpService.setTemPassWord(email, password);
            return true;
        }

        // Bước 2: Xác thực OTP và tạo user + role + Patient
        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            // Debug đầu vào
            Console.WriteLine($"[DEBUG] VerifyOtpAsync called with email: '{email}', otp: '{otp}'");

            // Lấy OTP từ cache
            var otpEntry = _otpService.getOtp(email);
            Console.WriteLine($"[DEBUG] OTP from cache: '{otpEntry}'");

            // So sánh OTP, loại bỏ khoảng trắng, phân biệt chữ hoa/thường nếu cần
            if (string.IsNullOrEmpty(otpEntry) || otpEntry.Trim() != otp?.Trim())
            {
                Console.WriteLine("[DEBUG] OTP does not match!");
                return false;
            }

            // Xóa OTP khỏi cache
            _otpService.RemoveOtp(email);

            // Lấy temporary password
            var password = _otpService.getTemPassWord(email);
            Console.WriteLine($"[DEBUG] Temporary password: '{password}'");

            if (string.IsNullOrEmpty(password))
            {
                Console.WriteLine("[DEBUG] Temporary password is null or empty!");
                return false;
            }

            // Tạo user mới
            var user = new AppUser
            {
                Email = email,
                UserName = email,
                EmailConfirmed = true,
                CreatedAt = DateTime.Now,
                FullName = " ",
                BirthOfDate = null,
                Gender = "",
                Address = " ",
                PhoneNumber = " "
            };

            var result = await _userManager.CreateAsync(user, password);

            // Debug lỗi nếu CreateAsync fail
            if (!result.Succeeded)
            {
                Console.WriteLine("[DEBUG] CreateAsync failed:");
                foreach (var err in result.Errors)
                    Console.WriteLine($" - {err.Description}");
                return false;
            }

            // Thêm role "Patient"
            var roleResult = await _userManager.AddToRoleAsync(user, "Patient");
            if (!roleResult.Succeeded)
            {
                Console.WriteLine("[DEBUG] AddToRoleAsync failed:");
                foreach (var err in roleResult.Errors)
                    Console.WriteLine($" - {err.Description}");
                return false;
            }

            // Tạo record Patient
            var patient = new Patient
            {
                UserId = user.Id,
                MedicalHistory = ""
            };
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            // Xóa temporary password sau khi hoàn tất
            _otpService.RemovePassWord(email);

            Console.WriteLine("[DEBUG] VerifyOtpAsync completed successfully!");
            return true;
        }


        // Bước 3: Hoàn tất đăng ký, cập nhật thông tin Patient
        public async Task<bool> CompleteRegisterAsync(string Email, string FullName, DateTime? BirthOfDate, string Gender, string Address, string PhoneNumber)
        {
       
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == Email);
            if (user == null)
                return false;

            // Cập nhật thông tin AppUser
            user.FullName = FullName;
            user.BirthOfDate = BirthOfDate;
            user.Gender = Gender;
            user.Address = Address;
            user.PhoneNumber = PhoneNumber;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }

        // Hàm login (ví dụ trả JWT)
        public async Task<AuthenticatedResponseDto> LoginAsync(LoginDto login)
        {
            if (login == null) return null;
            Console.WriteLine("Username" + login.Email + "Pass" + login.Password);
            var user = await _userManager.FindByEmailAsync(login.Email);
            if (user == null) return null;

            if (!await _userManager.CheckPasswordAsync(user, login.Password))
                return null;

            // Lấy roles và claims
            var roles = await _userManager.GetRolesAsync(user);
            var userClaims = await _userManager.GetClaimsAsync(user);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Name, user.UserName)
    };

            // Thêm role claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Thêm claim tùy chỉnh
            claims.AddRange(userClaims);

            // Tạo AccessToken
            var accessToken = _tokenService.GenerateAccessToken(claims);

            // Tạo RefreshToken
            var refreshToken = _tokenService.GenerateRefreshToken();

            // Lưu RefreshToken vào AspNetUserTokens
            await _userManager.SetAuthenticationTokenAsync(
                user,
                "MyApp",            
                "RefreshToken",     
                refreshToken
            );

            return new AuthenticatedResponseDto
            {
                Token = accessToken,
                RefreshToken = refreshToken
            };
        }
        public async Task<AuthenticatedResponseDto> RefreshTokenAsync(RefreshTokenRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.RefreshToken))
                return null;

            // Duyệt qua tất cả người dùng để tìm ai có refreshToken này
            var users = _userManager.Users.ToList();
            AppUser? user = null;

            foreach (var u in users)
            {
                var savedToken = await _userManager.GetAuthenticationTokenAsync(u, "MyApp", "RefreshToken");
                if (savedToken == request.RefreshToken)
                {
                    user = u;
                    break;
                }
            }

            if (user == null)
            {
                Console.WriteLine("Invalid refresh token");
                return null;
            }

            // Tạo claims mới cho user
            var roles = await _userManager.GetRolesAsync(user);
            var userClaims = await _userManager.GetClaimsAsync(user);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Name, user.UserName)
    };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            claims.AddRange(userClaims);

            // Sinh access token mới
            var newAccessToken = _tokenService.GenerateAccessToken(claims);

            // Sinh refresh token mới
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            // Ghi đè token cũ
            await _userManager.SetAuthenticationTokenAsync(
                user,
                "MyApp",
                "RefreshToken",
                newRefreshToken
            );

            // Trả về
            return new AuthenticatedResponseDto
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }
    }
    }
