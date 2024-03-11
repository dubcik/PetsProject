using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.Users.GetUserQuery;

namespace PetsProject.Server.Query.Users
{
    public class PostUserQuery : IUserPost
    {
        private readonly CustomerContext _dbContext;

        public PostUserQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<string> PostUsersAsync(AddUserDTO user)
        {
            var existing = await _dbContext.Users.AnyAsync(c =>
                                        c.Email == user.Email);
            if (existing) { return "failed: User exist"; }

            var newUser = new User
            {
                Email = user.Email,
                Login = user.Login,
                Password = user.Password,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,
                PhoneNumber = user.PhoneNumber,
                RoleId = user.RoleId,
            };
            newUser.HashPassword(user.Password);

            _dbContext.Users.Add(newUser);

            await _dbContext.SaveChangesAsync();

            return "success";
        }

        public class AddUserDTO
        {
            public long UserId { get; private set; }
            public string Email { get; set; }
            public string Login { set; get; }
            public  string Password { set; get; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public DateTime DateOfBirth { get; set; }
            public bool IsActive { get; set; }
            public string PhoneNumber { get; set; }
            public long RoleId { get; set; }

            public static AddUserDTO From(User user) => new AddUserDTO
            {
                UserId = user.UserId,
                Email = user.Email,
                Login = user.Login,
                Password = user.Password,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,
                PhoneNumber = user.PhoneNumber,
                RoleId = user.RoleId
            };
        }
    }
}
