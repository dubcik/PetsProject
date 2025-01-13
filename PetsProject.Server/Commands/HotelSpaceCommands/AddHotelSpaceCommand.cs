using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.HotelSpaceCommands
{
    public class AddHotelSpaceCommand : IRequest<bool>
    {
        public AddHotelSpaceDto HotelSpaceDto { get; set; }

        public AddHotelSpaceCommand(AddHotelSpaceDto hotelSpaceDto)
        {
            HotelSpaceDto = hotelSpaceDto;
        }
    }
}
