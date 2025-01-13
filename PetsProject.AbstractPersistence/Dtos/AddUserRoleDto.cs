namespace PetsProject.AbstractPersistence.Dtos
{
    public class AddUserRoleDto
    {
        public required string RoleName { get; set; }
        public required string Description { get; set; }
    }
}