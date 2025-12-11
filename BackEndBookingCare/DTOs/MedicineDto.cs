using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BackEndBookingCare.DTOs
{
    public class MedicineDto
    {
        public int id { set; get; }
        public string name { set; get; }

        public string unit { set; get; }

        public string function { set; get; }

        public DateTime creatAt { set; get; } = DateTime.Now;

        public DateTime updateAt { set; get; } = DateTime.Now;

        public string status { set; get; } = "Đang sử dụng ";
    }
}
