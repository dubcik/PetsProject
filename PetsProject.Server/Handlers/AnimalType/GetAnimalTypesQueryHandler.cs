using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.AnimalTypeQuery;

namespace PetsProject.Server.Handlers.AnimalType
{
    public class GetAnimalTypesQueryHandler : IRequestHandler<GetAnimalTypesQuery, IEnumerable<AnimalTypeDto>>
    {
        private readonly IAnimalTypesReadService _animalTypesReadService;

        public GetAnimalTypesQueryHandler(IAnimalTypesReadService animalTypesReadService)
        {
            _animalTypesReadService = animalTypesReadService;
        }

        public async Task<IEnumerable<AnimalTypeDto>> Handle(GetAnimalTypesQuery request, CancellationToken cancellationToken)
        {
            return await _animalTypesReadService.GetAllAnimalTypesAsync();
        }
    }
}