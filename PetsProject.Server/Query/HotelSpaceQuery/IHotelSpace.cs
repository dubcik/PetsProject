using static PetsProject.Server.Query.HotelSpaceQuery.HotelSpaceService;

namespace PetsProject.Server.Query.HotelSpaceQuery
{
    public interface IHotelSpace
    {
        public Task<IEnumerable<HotelSpaceDTO>> GetAllHotelSpacesAsync();
        public Task<HotelSpaceDTO> GetHotelSpaceByIdAsync(long id);
        public Task<string> PostHotelSpaceAsync(AddHotelSpaceDTO addHotelSpaceDTO);
        public Task<string> PutHotelSpaceAsync(long id, AddHotelSpaceDTO addHotelSpaceDTO);
        public Task<bool> DeleteHotelSpaceAsync(long id);
    }
}
