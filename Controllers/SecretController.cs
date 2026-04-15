using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class SecretController : ControllerBase
{
    [HttpGet]
    [Authorize] // <--- Vakten kollar biljetten här!
    public IActionResult GetSecret()
    {
        return Ok("Välkommen! Du ser detta för att du har en giltig biljett.");
    }
}