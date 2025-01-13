using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.HotelSpaceCommands
{
    public class UpdateHotelSpaceCommand : IRequest<bool>
    {
        public UpdateHotelSpaceDto UpdateHotelSpaceDto { get; set; }

        public UpdateHotelSpaceCommand(UpdateHotelSpaceDto updateHotelSpaceDto)
        {
            UpdateHotelSpaceDto = updateHotelSpaceDto;
        }
    }
}
