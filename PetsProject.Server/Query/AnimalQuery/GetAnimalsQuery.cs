using MediatR;
using PetsProject.Server.ViewModels;

namespace PetsProject.Server.Query.AnimalQuery
{
    public class GetAnimalsQuery : IRequest<IEnumerable<AnimalViewModels>>
    {
    }
}
