using PetsProject.AbstractPersistence.Dtos;
using MediatR;

namespace PetsProject.Server.Query.AnimalTypeQuery
{
    public class GetAnimalTypeByIdQuery : IRequest<AnimalTypeDto>
    {
        public long Id { get; set; }

        public GetAnimalTypeByIdQuery(long id)
        {
            Id = id;
        }
    }
}
