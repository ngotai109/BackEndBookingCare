namespace BackEndBookingCare.Models
{
    public class Medicine
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Function { get; set; }

        public DateTime CreateAt { set; get; }

        public DateTime UpdateAt { set; get; }

        public bool Status { set; get;}
        public ICollection<PrescriptionDetail> PrescriptionDetails { get; set; }
    }
}
