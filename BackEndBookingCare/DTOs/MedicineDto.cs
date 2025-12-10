using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BackEndBookingCare.DTOs
{
    public class MedicineDto
    {
        public int id { set; get; }
        public string name { set; get; }

        public string unit { set; get; }

        public string function { set; get; }
    }
}
