using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.HotelCommands;

namespace PetsProject.Server.Handlers.Hotel
{ 
    public class AddHotelCommandHandler : IRequestHandler<AddHotelCommand, bool>
    {
        private readonly IHotelsWriteService _hotelsWriteService;

        public AddHotelCommandHandler(IHotelsWriteService hotelsWriteService)
        {
            _hotelsWriteService = hotelsWriteService;
        }

        public async Task<bool> Handle(AddHotelCommand request, CancellationToken cancellationToken)
        {
            return await _hotelsWriteService.PostHotelAsync(request.HotelDto);
        }
    }
}
