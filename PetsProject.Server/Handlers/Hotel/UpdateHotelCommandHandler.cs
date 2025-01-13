using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.HotelCommands;

namespace PetsProject.Server.Handlers.Hotel
{
    public class UpdateHotelCommandHandler : IRequestHandler<UpdateHotelCommand, bool>
    {
        private readonly IHotelsWriteService _hotelsWriteService;

        public UpdateHotelCommandHandler(IHotelsWriteService hotelsWriteService)
        {
            _hotelsWriteService = hotelsWriteService;
        }

        public async Task<bool> Handle(UpdateHotelCommand request, CancellationToken cancellationToken)
        {
            return await _hotelsWriteService.PutHotelAsync(request.UpdateHotelDto);
        }
    }
}
