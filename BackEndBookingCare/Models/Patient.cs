namespace BackEndBookingCare.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string MedicalHistory { get; set; }

        public string UserId { set; get; }

        public ICollection<Appointment> Appointments { get; set; }
    }
}
