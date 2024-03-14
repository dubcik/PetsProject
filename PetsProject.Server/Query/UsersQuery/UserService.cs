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
        public async Task<UserDTO> GetUsersByIdAsync(long id)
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
        public async Task<string> PostUsersAsync(AddUserDTO addUserDTO)
        {
            var existing = await _dbContext.Users.AnyAsync(c =>
                                        c.Email == addUserDTO.Email);
            if (existing) 
            { 
                return "failed: User exist"; 
            }

            var newUser = new User
            {
                Email = addUserDTO.Email,
                Login = addUserDTO.Login,
                Password = addUserDTO.Password,
                FirstName = addUserDTO.FirstName,
                LastName = addUserDTO.LastName,
                DateOfBirth = addUserDTO.DateOfBirth,
                IsActive = addUserDTO.IsActive,
                PhoneNumber = addUserDTO.PhoneNumber,
                RoleId = addUserDTO.RoleId,
            };
            newUser.HashPassword(addUserDTO.Password);

            _dbContext.Users.Add(newUser);

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<string> PutUsersAsync(AddUserDTO addUserDTO)
        {
            var user = await _dbContext.Users.FindAsync(addUserDTO.Email);
            if (user == null)
            {
                return "failed: User does not exist";
            }

            user.Email = addUserDTO.Email;
            user.Login = addUserDTO.Login;
            if (!user.VerifyPassword(addUserDTO.Password))
            {
                user.HashPassword(addUserDTO.Password);
            }
            user.FirstName = addUserDTO.FirstName;
            user.LastName = addUserDTO.LastName;
            user.DateOfBirth = addUserDTO.DateOfBirth;
            user.IsActive = addUserDTO.IsActive;
            user.PhoneNumber = addUserDTO.PhoneNumber;
            user.RoleId = addUserDTO.RoleId;

            await _dbContext.SaveChangesAsync();

            return "success";
        }
        public async Task<bool> DeleteUserAsync(long id)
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
