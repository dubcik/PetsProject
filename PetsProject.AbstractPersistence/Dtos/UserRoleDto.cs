
namespace PetsProject.AbstractPersistence.Dtos
{
    public class UserRoleDto
    {
        public long Id { get; set; }
        public required string RoleName { get; set; }
        public required string Description { get; set; }
    }
}