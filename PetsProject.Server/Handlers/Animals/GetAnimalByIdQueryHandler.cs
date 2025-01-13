using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Query.AnimalQuery;
using PetsProject.Server.ViewModelExtention;
using PetsProject.Server.ViewModels;

namespace PetsProject.Server.Handlers.Animals
{
    public class GetAnimalByIdQueryHandler : IRequestHandler<GetAnimalByIdQuery, AnimalViewModels?>
    {
        private readonly IAnimalsReadService _animalsReadService;

        public GetAnimalByIdQueryHandler(IAnimalsReadService animalsReadService)
        {
            _animalsReadService = animalsReadService;
        }

        public async Task<AnimalViewModels?> Handle(GetAnimalByIdQuery request, CancellationToken cancellationToken)
        {
            var animal = await _animalsReadService.GetAnimalByIdAsync(request.Id);
            return animal == null ? null : AnimalModelExtention.ToView(animal);
        }
    }
}
