using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.HotelSpaceCommands;

namespace PetsProject.Server.Handlers.HotelSpace
{
    public class DeleteHotelSpaceCommandHandler : IRequestHandler<DeleteHotelSpaceCommand, bool>
    {
        private readonly IHotelSpacesWriteService _hotelSpacesWriteService;

        public DeleteHotelSpaceCommandHandler(IHotelSpacesWriteService hotelSpacesWriteService)
        {
            _hotelSpacesWriteService = hotelSpacesWriteService;
        }

        public async Task<bool> Handle(DeleteHotelSpaceCommand request, CancellationToken cancellationToken)
        {
            return await _hotelSpacesWriteService.DeleteHotelSpaceAsync(request.Id);
        }
    }
}
