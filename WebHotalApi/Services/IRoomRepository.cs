using WebHotalApi.DTOs;
using WebHotalApi.Model;
using System.Threading.Tasks;
namespace WebHotalApi.Services
{
    public interface IRoomRepository
    {
        Task<PagedResult<Room>> SearchRoomsAsync(RoomSearchDto dto);
        Task<IEnumerable<RoomType>> GetRoomTypesAsync();
        Task<Room> CreateRoomAsync(Room room);
        Task<Room> UpdateRoomAsync(Room room);
        Task<bool> DeleteRoomAsync(int id);
        Task<Room> GetRoomByIdAsync(int id);
        Task<IEnumerable<Room>> GetAllRoomsAsync();

    }
}
