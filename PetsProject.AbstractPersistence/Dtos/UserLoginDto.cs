
namespace PetsProject.AbstractPersistence.Dtos
{
    public class UserLoginDto
    {
        public long Id { get; set; }
        public required string Email { get; set; }
        public required string Login { set; get; }
        public required string Password { set; get; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateTime DateOfBirth { get; set; }
        public required bool IsActive { get; set; }
        public required string PhoneNumber { get; set; }
        public required long RoleId { get; set; }
        public required byte[] Salt { get; set; }
    }
}
