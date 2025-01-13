using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.HotelSpaceCommands;

namespace PetsProject.Server.Handlers.HotelSpace
{
    public class UpdateHotelSpaceCommandHandler : IRequestHandler<UpdateHotelSpaceCommand, bool>
    {
        private readonly IHotelSpacesWriteService _hotelSpacesWriteService;

        public UpdateHotelSpaceCommandHandler(IHotelSpacesWriteService hotelSpacesWriteService)
        {
            _hotelSpacesWriteService = hotelSpacesWriteService;
        }

        public async Task<bool> Handle(UpdateHotelSpaceCommand request, CancellationToken cancellationToken)
        {
            return await _hotelSpacesWriteService.PutHotelSpaceAsync(request.UpdateHotelSpaceDto);
        }
    }
}
