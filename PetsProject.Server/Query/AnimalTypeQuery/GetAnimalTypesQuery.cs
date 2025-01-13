using PetsProject.AbstractPersistence.Dtos;
using MediatR;

namespace PetsProject.Server.Query.AnimalTypeQuery
{
    public class GetAnimalTypesQuery : IRequest<IEnumerable<AnimalTypeDto>>
    {
    }
}
