using Microsoft.EntityFrameworkCore;
using projectapi.Models;

namespace projectapi.Repos
{
    public class RoomRepository : Repository<Room>, IRoomRepository
    {
        
        private readonly Mycontext context;
        public RoomRepository(Mycontext context) : base(context)
        {
            this.context = context;
        }
        public async Task<Room> GetRoomWithTypeAsync(int id)
        {
            return await context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
        public async Task<List<Booking>> GetAllWithDetailsAsync()
        {
            return await context.Bookings
                .Include(b => b.User)
                .Include(b => b.Room)
                .ToListAsync();
        }

    }
}
