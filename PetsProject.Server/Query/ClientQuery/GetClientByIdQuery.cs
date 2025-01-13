using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.ClientQuery
{
    public class GetClientByIdQuery : IRequest<ClientDto>
    {
        public long Id { get; set; }

        public GetClientByIdQuery(long id)
        {
            Id = id;
        }
    }
}
