using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Query.AnimalQuery;
using PetsProject.Server.ViewModelExtention;
using PetsProject.Server.ViewModels;

namespace PetsProject.Server.Handlers.Animals
{
    public class GetAnimalsQueryHandler : IRequestHandler<GetAnimalsQuery, IEnumerable<AnimalViewModels>>
    {
        private readonly IAnimalsReadService _animalsReadService;

        public GetAnimalsQueryHandler(IAnimalsReadService animalsReadService)
        {
            _animalsReadService = animalsReadService;
        }

        public async Task<IEnumerable<AnimalViewModels>> Handle(GetAnimalsQuery request, CancellationToken cancellationToken)
        {
            var animals = await _animalsReadService.GetAllAnimalsAsync();
            return AnimalModelExtention.ToListView(animals);
        }
    }
}
