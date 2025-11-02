using projectapi.Models;
using projectapi.Repos;

namespace projectapi.UnitsofWork
{
    public interface IUnitOfWork
    {
        IRepository<RoomType> RoomTypes { get; }
        IRoomRepository Rooms { get; }
        IBookingRepository Bookings { get; }
        IRepository<Payment> Payments { get; }
        Task<int> SaveChangesAsync();
        
    }
}
