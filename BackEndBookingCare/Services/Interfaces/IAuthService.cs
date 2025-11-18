using BackEndBookingCare.DTOs;

namespace BackEndBookingCare.Services.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(string email, string password);
        Task<bool> VerifyOtpAsync(string email, string otp);
        Task<AuthenticatedResponseDto> LoginAsync(LoginDto login);

        Task<bool> CompleteRegisterAsync(string Email, string FullName, DateTime? BirthOfDate, string Gender, string Address, string PhoneNumber);
        Task<AuthenticatedResponseDto> RefreshTokenAsync(RefreshTokenRequest request);
    }
}
