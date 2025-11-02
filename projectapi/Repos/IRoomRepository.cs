using projectapi.Models;

namespace projectapi.Repos
{
    public interface IRoomRepository : IRepository<Room>
    {
        Task<Room> GetRoomWithTypeAsync(int id);
        
    }
}
