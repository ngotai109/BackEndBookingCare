using System.ComponentModel.DataAnnotations;

namespace BackEndBookingCare.DTOs
{
    public class CompleteRegisterDto
    {
        [Required]
        public string Email { set; get; }
        [Required]
        public string FullName { set; get; } 
        public DateTime? BirthOfDate { set; get; }

        public string Gender { set; get; }

        [Required]
        public string Address { set; get; }

        [Required,StringLength(10, MinimumLength =10)]
        public string PhoneNumber { set; get; }
    }
}
