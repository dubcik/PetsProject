using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.HotelSpaceCommands;

namespace PetsProject.Server.Handlers.HotelSpace
{ 
    public class AddHotelSpaceCommandHandler : IRequestHandler<AddHotelSpaceCommand, bool>
    {
        private readonly IHotelSpacesWriteService _hotelSpacesWriteService;

        public AddHotelSpaceCommandHandler(IHotelSpacesWriteService hotelSpacesWriteService)
        {
            _hotelSpacesWriteService = hotelSpacesWriteService;
        }

        public async Task<bool> Handle(AddHotelSpaceCommand request, CancellationToken cancellationToken)
        {
            return await _hotelSpacesWriteService.PostHotelSpaceAsync(request.HotelSpaceDto);
        }
    }
}
