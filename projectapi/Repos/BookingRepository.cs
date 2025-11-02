using Microsoft.EntityFrameworkCore;
using projectapi.Models;

namespace projectapi.Repos
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        private readonly Mycontext context;
        public BookingRepository(Mycontext context) : base(context)
        {
            this.context = context;
        }

        public async Task<List<Booking>> GetAllWithDetailsAsync()
        {
            return await context.Bookings
                .Include(b => b.User)
                .Include(b => b.Room)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetByUserIdWithDetailsAsync(string userId)
        {
            return await context.Bookings
                .Include(b => b.User)
                .Include(b => b.Room)
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }
        public async Task<Booking> GetByIdWithRoomAsync(int id)
        {
            return await context.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
