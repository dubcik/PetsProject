using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;

namespace PetsProject.Server.Query.UsersQuery
{
    public class UserService : IUser
    {
        private readonly CustomerContext _dbContext;

        public UserService(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            return (await _dbContext.Users
                .Select(user => UserDTO.From(user))
                .ToListAsync())
                .OrderBy(d => d.UserId).ToList();
        }
        public async Task<UserDTO> GetUsersByIdAsync(int id)
        {
            var response = new UserDTO();
            try {
                response = await _dbContext.Users
                .Where(user => user.UserId == id)
                .Select(user => UserDTO.From(user))
                .SingleAsync();
                }        
            catch (Exception ex)
            {
                response = null;
            }
            return response;
        }
        public async Task<string> PostUsersAsync(AddUserDTO user)
        {
            var existing = await _dbContext.Users.AnyAsync(c =>
                                        c.Email == user.Email);
            if (existing) 
            { 
                return "failed: User exist"; 
            }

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
        public async Task<string> PutUsersAsync(AddUserDTO userDTO)
        {
            var user = await _dbContext.Users.FindAsync(userDTO.UserId);
            if (user == null)
            {
                return "failed: User exist";
            }

            user.Email = userDTO.Email;
            user.Login = userDTO.Login;
            if (!user.VerifyPassword(userDTO.Password))
            {
                user.HashPassword(userDTO.Password);
            }
            user.FirstName = userDTO.FirstName;
            user.LastName = userDTO.LastName;
            user.DateOfBirth = userDTO.DateOfBirth;
            user.IsActive = userDTO.IsActive;
            user.PhoneNumber = userDTO.PhoneNumber;
            user.RoleId = userDTO.RoleId;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _dbContext.Users.FindAsync(id);
            if (user == null) return false;

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public class UserDTO
        {
            public long UserId { get; private set; }
            public string Email { get; set; }
            public string Login { set; get; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public DateTime DateOfBirth { get; set; }
            public bool IsActive { get; set; }
            public string PhoneNumber { get; set; }
            public long RoleId { get; set; }

            public static UserDTO From(User user) => new UserDTO
            {
                UserId = user.UserId,
                Email = user.Email,
                Login = user.Login,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,
                PhoneNumber = user.PhoneNumber,
                RoleId = user.RoleId
            };
        }
        public class AddUserDTO
        {
            public long UserId { get; private set; }
            public string Email { get; set; }
            public string Login { set; get; }
            public string Password { set; get; }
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
