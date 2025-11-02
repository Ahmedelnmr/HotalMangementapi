// Services/IRoomService.cs
using projectapi.Dtos;

namespace projectapi.Services
{
    public interface IRoomService
    {
        Task<List<RoomTypeDto>> GetAllRoomTypesAsync();
        Task<List<RoomDto>> GetAvailableRoomsAsync();
        Task<RoomDto> GetRoomByIdAsync(int id);
    }
}

