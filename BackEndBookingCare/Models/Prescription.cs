namespace BackEndBookingCare.Models
{
    public class Prescription
    {
        public int Id { get; set; }
        public string Diagnosis { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Quan hệ 1-1 với Appointment
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }

        public ICollection<PrescriptionDetail> PrescriptionDetails { get; set; }
    }
}
