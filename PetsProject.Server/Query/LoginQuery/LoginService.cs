using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PetsProject.Persistence.Migrations;
using PetsProject.Server.Dto;
using PetsProject.Server.Query.Token;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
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
            //user service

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
            var userId = user.Id.ToString();
            var userLogin = user.Login;
            return GenerateToken(userId, userLogin, user.RoleId == 1 ? "Admin" : "Manager");           
        }
        public async Task<string> OAuthLoginAsync(string email, IEnumerable<ClaimsGoogle>? claimsGoogle = null)
        {
            /* var user = await _dbContext.Users
                 .Where(u => u.Email == email)
                 .FirstOrDefaultAsync();

             if (user == null)
             {
                 string passwordClaim = email;
                 if (claimsGoogle != null) 
                 {
                     passwordClaim = claimsGoogle.FirstOrDefault(c => c.Type == "sub")?.Value ?? email;
                 }
                 user = new User
                 {
                     Email = email,
                     Login = email,
                     Password = passwordClaim,
                     FirstName = "OAuth", 
                     LastName = "User",
                     DateOfBirth = DateTime.UtcNow,
                     IsActive = true,
                     RoleId = 2, // Manager
                 };
                 user.HashPassword(passwordClaim);
                 _dbContext.Users.Add(user);
                 await _dbContext.SaveChangesAsync();
             }

             return GenerateToken(user, "Manager");*/
            await Task.CompletedTask;
            return "true";
        }

        private string GenerateToken(string userId, string userLogin, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var tokenId = Guid.NewGuid().ToString();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userLogin),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Jti, tokenId)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<ApiResponse<string>> LogoutAsync(string tokenId)
        {
            if (string.IsNullOrEmpty(tokenId))
            {
                return new ApiResponse<string>(null, "Fail: token does not exist", false);
            }

            await TokenBlacklist.BlacklistTokenAsync(tokenId, DateTime.UtcNow.AddMinutes(30));
            return new ApiResponse<string>("successful", "Logout successful", true);
        }

        public byte[] GenerateSalt()
        {
            byte[] salt = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        public string HashPassword(string password)
        {
            var salt = GenerateSalt();

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);
                byte[] hashBytes = new byte[64];

                Array.Copy(salt, 0, hashBytes, 0, 32);
                Array.Copy(hash, 0, hashBytes, 32, 32);

               return Convert.ToBase64String(hashBytes);
            }
        }

    }
    public class LoginModel
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }

    public class ClaimsGoogle
    {
        public string Issuer { get; set; }
        public string OriginalIssuer { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public ClaimsGoogle(string issuer, string originalIssuer, string type, string value) {
            Issuer = issuer;
            OriginalIssuer = originalIssuer;
            Type = type;
            Value = value;
        }
    }
}
