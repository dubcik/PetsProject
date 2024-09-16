namespace PetsProject.AbstractPersistence.Dto
{
    public class UpdateUserRoleDto
    {
        public long Id { get; set; }
        public required string RoleName { get; set; }
        public required string Description { get; set; }
    }
}