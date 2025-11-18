using Microsoft.Extensions.Caching.Memory;
using MimeKit.Cryptography;
namespace BackEndBookingCare.Services
{
    public class OtpService
    {
        private readonly IMemoryCache _cache;

        public OtpService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public void setOtp(string email, string otp)
        {
            _cache.Set($"OTP_{email}", otp, TimeSpan.FromMinutes(5));
        }
        public string getOtp(string email)
        {
            _cache.TryGetValue($"OTP_{email}", out string otp);
            return otp;
        }
        public void RemoveOtp(string email)
        {
            _cache.Remove($"OTP_{email}");
        }

        public void setTemPassWord(string email, string password)
        {
            _cache.Set($"PASS_{email}", password);
        }
        public string getTemPassWord(string email)
        {
            _cache.TryGetValue($"PASS_{email}", out string password);
            return password;
        }
        public void RemovePassWord(string email)
        {
            _cache.Remove($"PASS_{email}");
        }

    }
}
