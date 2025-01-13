using MediatR;
using PetsProject.Server.ViewModels;

namespace PetsProject.Server.Query.AnimalQuery
{
    public class GetAnimalByIdQuery : IRequest<AnimalViewModels>
    {
        public long Id { get; set; }

        public GetAnimalByIdQuery(long id)
        {
            Id = id;
        }
    }
}
