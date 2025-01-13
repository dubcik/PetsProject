using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.ClientQuery
{
    public class GetClientsQuery : IRequest<IEnumerable<ClientDto>>
    {
    }
}
