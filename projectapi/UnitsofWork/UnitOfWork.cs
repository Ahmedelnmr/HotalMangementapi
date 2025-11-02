using projectapi.Models;
using projectapi.Repos;

namespace projectapi.UnitsofWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Mycontext _context;

        private IRepository<RoomType> _roomTypes;
        private IRoomRepository _rooms;
        private IBookingRepository _bookings;
        private IRepository<Payment> _payments;

        public UnitOfWork(Mycontext context)
        {
            _context = context;
        }
      

        public IRepository<RoomType> RoomTypes
        {
            get
            {
                if (_roomTypes == null)
                    _roomTypes = new Repository<RoomType>(_context);
                return _roomTypes;
            }
        }

        public IRoomRepository Rooms
        {
            get
            {
                if (_rooms == null)
                    _rooms = new RoomRepository(_context);
                return _rooms;
            }
        }

        public IBookingRepository Bookings
        {
            get
            {
                if (_bookings == null)
                    _bookings = new BookingRepository(_context);
                return _bookings;
            }
        }

        public IRepository<Payment> Payments
        {
            get
            {
                if (_payments == null)
                    _payments = new Repository<Payment>(_context);
                return _payments;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
