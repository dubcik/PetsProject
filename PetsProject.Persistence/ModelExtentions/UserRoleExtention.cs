
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.ModelExtentions
{
    public static class UserRoleExtention
    {
        public static UserRoleDto ToDto(this UserRole userRole) => new()
        {
            Id = userRole.Id,
            RoleName = userRole.RoleName,
            Description = userRole.Description
        };

        public static List<UserRoleDto> ToListDto(this List<UserRole> userRole) =>
            userRole.Select(userRole => userRole.ToDto()).ToList();

        public static UserRole FromDto(AddUserRoleDto userRole) => new()
        {
            RoleName = userRole.RoleName,
            Description = userRole.Description
        }; 
        public static UserRole FromDto(UpdateUserRoleDto userRole) => new()
        {
            Id = userRole.Id,
            RoleName = userRole.RoleName,
            Description = userRole.Description
        };
    }
}
