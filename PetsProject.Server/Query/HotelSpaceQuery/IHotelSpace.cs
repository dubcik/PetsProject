using static PetsProject.Server.Query.HotelSpaceQuery.HotelSpaceService;

namespace PetsProject.Server.Query.HotelSpaceQuery
{
    public interface IHotelSpace
    {
        public Task<IEnumerable<HotelSpaceDTO>> GetAllHotelSpacesAsync();
        public Task<HotelSpaceDTO> GetHotelSpaceByIdAsync(int id);
        public Task<string> PostHotelSpaceAsync(AddHotelSpaceDTO user);
        public Task<string> PutHotelSpaceAsync(HotelSpaceDTO userDTO);
        public Task<bool> DeleteHotelSpaceAsync(int id);
    }
}
