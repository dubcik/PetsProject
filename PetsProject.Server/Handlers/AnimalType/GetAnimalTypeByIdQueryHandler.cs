using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.AnimalTypeQuery;

namespace PetsProject.Server.Handlers.AnimalType
{
    public class GetAnimalTypeByIdQueryHandler : IRequestHandler<GetAnimalTypeByIdQuery, AnimalTypeDto?>
    {
        private readonly IAnimalTypesReadService _animalTypesReadService;

        public GetAnimalTypeByIdQueryHandler(IAnimalTypesReadService animalTypesReadServices)
        {
            _animalTypesReadService = animalTypesReadServices;
        }

        public async Task<AnimalTypeDto?> Handle(GetAnimalTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var animalType = await _animalTypesReadService.GetAnimalTypeByIdAsync(request.Id);
            return animalType == null ? null : animalType;
        }
    }
}
