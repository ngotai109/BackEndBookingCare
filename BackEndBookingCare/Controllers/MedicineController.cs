using Microsoft.AspNetCore.Mvc;
using BackEndBookingCare.Data;
using BackEndBookingCare.Models;
using BackEndBookingCare.DTOs;
using Microsoft.EntityFrameworkCore;
namespace BackEndBookingCare.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MedicineController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/medicine
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MedicineDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid medicine data");

            var medicine = new Medicine
            {
                Name = dto.name,
                Unit = dto.unit,
                Function = dto.function
            };

            await _context.Medicines.AddAsync(medicine);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Thêm thuốc thành công",
                data = medicine
            });
        }

        // GET: api/medicine
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Medicines
                .Select(x => new MedicineDto
                {
                    id = x.Id,
                    name = x.Name,
                    unit = x.Unit,
                    function = x.Function
                }).ToListAsync();

            return Ok(list);
        }

        // GET: api/medicine/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);

            if (medicine == null)
                return NotFound("Không tìm thấy thuốc");

            return Ok(medicine);
        }

        // PUT: api/medicine/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MedicineDto dto)
        {
            var medicineUpdate = await _context.Medicines.FirstOrDefaultAsync(m => m.Id == id);

            if (medicineUpdate == null)
                return NotFound("Không tìm thấy thuốc");

            medicineUpdate.Name = dto.name;
            medicineUpdate.Unit = dto.unit;
            medicineUpdate.Function = dto.function;

            await _context.SaveChangesAsync();

            return Ok("Cập nhật thuốc thành công");
        }

        // DELETE: api/medicine/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var medicineDelete = await _context.Medicines.FirstOrDefaultAsync(m => m.Id == id);

            if (medicineDelete == null)
                return NotFound("Không tìm thấy thuốc cần xóa");

            _context.Medicines.Remove(medicineDelete);
            await _context.SaveChangesAsync();

            return Ok("Xóa thuốc thành công");
        }
    }
}
