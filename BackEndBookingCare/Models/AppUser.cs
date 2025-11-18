using Microsoft.AspNetCore.Identity;

namespace BackEndBookingCare.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthOfDate { get; set; }
        public string Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public Doctor Doctor { get; set; }
    }
}
