using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.HotelCommands;

namespace PetsProject.Server.Handlers.Hotel
{
    public class DeleteHotelCommandHandler : IRequestHandler<DeleteHotelCommand, bool>
    {
        private readonly IHotelsWriteService _hotelsWriteService;

        public DeleteHotelCommandHandler(IHotelsWriteService hotelsWriteService)
        {
            _hotelsWriteService = hotelsWriteService;
        }

        public async Task<bool> Handle(DeleteHotelCommand request, CancellationToken cancellationToken)
        {
            return await _hotelsWriteService.DeleteHotelAsync(request.Id);
        }
    }
}
