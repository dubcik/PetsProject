using static PetsProject.Server.Query.HotelQuery.HotelService;

namespace PetsProject.Server.Query.HotelQuery
{
    public interface IHotel
    {
        public Task<IEnumerable<HotelDTO>> GetAllHotelsAsync();
        public Task<HotelDTO> GetHotelByIdAsync(long id);
        public Task<string> PostHotelAsync(AddHotelDTO addHotelDTO);
        public Task<string> PutHotelAsync(long id, AddHotelDTO addHotelDTO);
        public Task<bool> DeleteHotelAsync(long id);
    }
}
