using Microsoft.AspNetCore.Mvc;
using static PetsProject.Server.Query.Users.GetUserQuery;
using static PetsProject.Server.Query.Users.PostUserQuery;

namespace PetsProject.Server.Query.Users
{
    public class PutUserQuery : IUserPut
    {

        private readonly CustomerContext _dbContext;

        public PutUserQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<UserDTO> PutUsersAsync(int id, AddUserDTO userDTO)
        {
            var user = await _dbContext.Users.FindAsync(id);
            if (user == null)
            {
                return null;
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

            var updatedUserDTO = UserDTO.From(await _dbContext.Users.FindAsync(id));
            return updatedUserDTO;
        }
    }
}
