using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PatientController : ControllerBase   
{
    [HttpGet]
    public IActionResult GetDoctor()
    {
        return Ok("API ok!");
    }
}
