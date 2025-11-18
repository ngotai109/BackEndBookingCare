namespace BackEndBookingCare.Models
{
    public class PrescriptionDetail
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public string Dosage { get; set; }
        public string Instructions { get; set; }

        // FK
        public int PrescriptionId { get; set; }
        public Prescription Prescription { get; set; }

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; }
    }
}
