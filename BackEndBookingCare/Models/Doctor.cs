using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;

namespace BackEndBookingCare.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        public string Degree { get; set; }

        public int YearsOfExp { get; set; }

        // Khóa ngoại
        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }

        // Quan hệ 1-n với Appointment
        public ICollection<Appointment> Appointments { get; set; }
    }
}
