
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;

namespace PetsProject.Server.Query.Users
{
    public class GetUserQuery : IUserGet
    {
        private readonly CustomerContext _dbContext;

        public GetUserQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            return (await _dbContext.Users
                .Select(user => UserDTO.From(user))
                .ToListAsync())
                .OrderBy(d => d.FirstName).ToList();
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

        public class UserDTO
        {
            public int UserId { get; private set; }
            public string Email { get; set; }
            public string Login { set; get; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public DateTime DateOfBirth { get; set; }
            public bool IsActive { get; set; }
            public string PhoneNumber { get; set; }
            public int RoleId { get; set; }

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
    }
}
