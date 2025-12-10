using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class DoctorController : ControllerBase
{
    [HttpGet]
    public IActionResult GetDoctor()
    {
        return Ok("API ok!");
    }
}
