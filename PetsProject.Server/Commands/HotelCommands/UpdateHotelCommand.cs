using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.HotelCommands
{
    public class UpdateHotelCommand : IRequest<bool>
    {
        public UpdateHotelDto UpdateHotelDto { get; set; }

        public UpdateHotelCommand(UpdateHotelDto updateHotelDto)
        {
            UpdateHotelDto = updateHotelDto;
        }
    }
}
