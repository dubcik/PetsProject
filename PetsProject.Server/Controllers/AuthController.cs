using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PetsProject.Server.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly CustomerContext _context; 
    private readonly IConfiguration _configuration;

    public AuthController(CustomerContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<ActionResult<User>> Login([FromBody] LoginModel login)
    {
        var user = await _context.Users
            .Where(u => u.Login == login.Username)
            .FirstOrDefaultAsync();

        if (user == null || !user.VerifyPassword(login.Password))
        {
            return Unauthorized();
        }
        // Token creation logic
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Login),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim(ClaimTypes.Role, "Manager")
                // Add more claims as needed
            }),
            Expires = DateTime.UtcNow.AddDays(7), // Token expiration time
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return Ok(new { Token = tokenString });
        /* with no token
        // Use VerifyPassword to check if the password is correct
        if (!user.VerifyPassword(login.Password))
        {
            return Unauthorized("Invalid password.");
        }

        // Here you would generate a token or a similar authentication ticket
        // For demonstration, we're just returning the user (without sensitive data like password)

        return Ok(new { Message = "Login successful", User = user.Login });*/
    }
}

// Simple login model for demonstration
public class LoginModel
{
    public string Username { get; set; }
    public string Password { get; set; }
}
