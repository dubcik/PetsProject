using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Server.ViewModels;

namespace PetsProject.Server.ViewModelExtention
{
    public static class LoginModelExtention
    {
        public static LoginViewModels ToView(this UserDto user) => new()
        {
            Id = user.Id,
            Email = user.Email,
            Login = user.Login,
            FirstName = user.Login,
            LastName = user.LastName,
            DateOfBirth = user.DateOfBirth,
            IsActive = user.IsActive,
            PhoneNumber = user.PhoneNumber,
            RoleId = user.RoleId
        };
    }
}
