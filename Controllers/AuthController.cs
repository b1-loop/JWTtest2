using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    public AuthController(IConfiguration config) => _config = config;

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginModel model)
    {
        // Vi kollar om användaren är "admin" med lösenord "123"
        if (model.Username == "admin" && model.Password == "123")
        {
            var token = GenerateJwtToken(model.Username);
            return Ok(new { MyToken = token });
        }
        return Unauthorized("Fel namn eller lösenord!");
    }

    private string GenerateJwtToken(string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Här skriver vi infon på biljetten - Måste matcha appsettings!
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: new[] { new Claim(ClaimTypes.Name, username) },
            expires: DateTime.Now.AddMinutes(30),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

// En enkel klass för att ta emot inloggningsinfon
public class LoginModel
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}