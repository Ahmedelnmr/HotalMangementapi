using projectapi.Models;

namespace projectapi.Repos
{
    public interface IBookingRepository: IRepository<Booking>
    {
        Task<List<Booking>> GetAllWithDetailsAsync();
        Task<List<Booking>> GetByUserIdWithDetailsAsync(string userId);
        Task<Booking> GetByIdWithRoomAsync(int id);
    }
}
