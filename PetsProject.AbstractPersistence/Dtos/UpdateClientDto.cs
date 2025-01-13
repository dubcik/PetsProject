

namespace PetsProject.AbstractPersistence.Dtos
{
    public class UpdateClientDto
    {
        public long Id { get; set; }
        public required string IDNP { get; set; }
        public required string Surname { set; get; }
        public required string Name { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Address { get; set; }
        public DateTime CreatedDate { get; set; }
        public required string VeterinarName { get; set; }
        public required string VeterinarContact { get; set; }
    }
}
