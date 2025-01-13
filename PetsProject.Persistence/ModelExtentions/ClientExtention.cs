
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.ModelExtentions
{
    public static class ClientExtention
    {
        public static ClientDto ToDto(this Client client) => new()
        {
            Id = client.Id,
            IDNP = client.IDNP,
            Surname = client.Surname,
            Name = client.Name,
            PhoneNumber = client.PhoneNumber,
            Address = client.Address,
            CreatedDate = client.CreatedDate,
            VeterinarName = client.VeterinarName,
            VeterinarContact = client.VeterinarContact,
            Animals = client.Animals?.Select(animal => new AnimalDto
            {
                Id = animal.Id,
                Name = animal.Name,
                AnimalTypeId = animal.AnimalTypeId,
                ClientId = animal.ClientId,
            }).ToList()
        };

        public static List<ClientDto> ToListDto(this List<Client> client) =>
            client.Select(client => client.ToDto()).ToList();

        public static Client FromDto(AddClientDto client) => new()
        {
            IDNP = client.IDNP,
            Surname = client.Surname,
            Name = client.Name,
            PhoneNumber = client.PhoneNumber,
            Address = client.Address,
            CreatedDate = client.CreatedDate,
            VeterinarName = client.VeterinarName,
            VeterinarContact = client.VeterinarContact
        }; 
        public static Client FromDto(UpdateClientDto client) => new()
        {
            Id = client.Id,
            IDNP = client.IDNP,
            Surname = client.Surname,
            Name = client.Name,
            PhoneNumber = client.PhoneNumber,
            Address = client.Address,
            CreatedDate = client.CreatedDate,
            VeterinarName = client.VeterinarName,
            VeterinarContact = client.VeterinarContact
        };
    }
}
