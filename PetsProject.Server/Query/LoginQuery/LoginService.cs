using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PetsProject.Server.Query.Token;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PetsProject.Server.Query.LoginQuery
{
    public class LoginService : ILogin
    {
        private readonly CustomerContext _dbContext;
        private readonly IConfiguration _configuration;

        public LoginService(CustomerContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;

            _configuration = configuration;
        }

        public async Task<string> LoginAsync(LoginModel login)
        {
            var user = await _dbContext.Users
                .Where(u => u.Login == login.Username)
                .FirstOrDefaultAsync();

            if (user == null || !user.VerifyPassword(login.Password))
            {
                return "Unauthorized";
            }
            // Token creation logic
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenId = Guid.NewGuid().ToString();
            var role = user.RoleId == 1 ? "Admin" : "Manager";
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Login),
                    new Claim(ClaimTypes.Role, role),
                    new Claim(JwtRegisteredClaimNames.Jti, tokenId)

                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return tokenString;
        }

        [HttpPost("logout")]
        public async Task<string> LogoutAsync(string tokenId)
        {
            if (!string.IsNullOrEmpty(tokenId))
            {
                TokenBlacklist.BlacklistToken(tokenId, DateTime.UtcNow.AddMinutes(30));
            }
            else
            {
                return "fail: token does not exist";
            }
            return "successful";
        }

    }
    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
