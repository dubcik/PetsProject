
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.ModelExtentions
{
    public static class UserExtention
    {
        public static UserDto ToDto(this User user) => new()
        {
            Id = user.Id,
            Email = user.Email,
            Login = user.Login,
            FirstName = user.FirstName,
            LastName = user.LastName,
            DateOfBirth = user.DateOfBirth,
            IsActive = user.IsActive,
            PhoneNumber = user.PhoneNumber,
            RoleId = user.RoleId
        };

        public static List<UserDto> ToListDto(this List<User> userRole) =>
            userRole.Select(userRole => userRole.ToDto()).ToList();

        public static User FromDto(AddUserDto user) => new()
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
        public static User FromDto(UpdateUserDto user) => new()
        {
            Id = user.Id,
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
