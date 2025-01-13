using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.HotelCommands
{
    public class AddHotelCommand : IRequest<bool>
    {
        public AddHotelDto HotelDto { get; set; }

        public AddHotelCommand(AddHotelDto hotelDto)
        {
            HotelDto = hotelDto;
        }
    }
}
