using System.ComponentModel.DataAnnotations;

namespace BackEndBookingCare.DTOs
{
    public class VerifyOtpDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(6, MinimumLength = 6)]
        public string Otp { get; set; }
    }
}
