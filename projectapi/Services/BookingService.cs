using projectapi.Dtos;
using projectapi.Models;
using projectapi.UnitsofWork;

namespace projectapi.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BookingDto> CreateBookingAsync(CreateBookingDto dto, string userId)
        {
       
            var room = await _unitOfWork.Rooms.GetRoomWithTypeAsync(dto.RoomId);

            if (room == null || room.RoomType == null || !room.IsAvailable)
                return null;

            var nights = (dto.CheckOutDate - dto.CheckInDate).Days;
            if (nights <= 0) return null;

            var totalPrice = room.RoomType.PricePerNight * nights;

            var booking = new Booking
            {
                UserId = userId,
                RoomId = dto.RoomId,
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                TotalPrice = totalPrice,
                Status = "Pending"
            };

            room.IsAvailable = false;

            await _unitOfWork.Bookings.AddAsync(booking);
            await _unitOfWork.SaveChangesAsync();

            return new BookingDto
            {
                Id = booking.Id,
                RoomNumber = room.RoomNumber,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status
            };
        }
        public async Task<List<BookingDto>> GetUserBookingsAsync(string userId)
        {
            var bookings = await _unitOfWork.Bookings.GetByUserIdWithDetailsAsync(userId);

            return bookings.Select(b => new BookingDto
            {
                Id = b.Id,
                UserName = b.User.UserName,
                RoomNumber = b.Room.RoomNumber,
                CheckInDate = b.CheckInDate,
                CheckOutDate = b.CheckOutDate,
                TotalPrice = b.TotalPrice,
                Status = b.Status
            }).ToList();
        }

        public async Task<List<BookingDto>> GetAllBookingsAsync()
        {
            var bookings = await _unitOfWork.Bookings.GetAllWithDetailsAsync();

            return bookings.Select(b => new BookingDto
            {
                Id = b.Id,
                UserName = b.User.UserName,
                RoomNumber = b.Room.RoomNumber,
                CheckInDate = b.CheckInDate,
                CheckOutDate = b.CheckOutDate,
                TotalPrice = b.TotalPrice,
                Status = b.Status
            }).ToList();
        }

        public async Task<bool> UpdateBookingStatusAsync(int bookingId, string status)
        {
            var booking = await _unitOfWork.Bookings.GetByIdWithRoomAsync(bookingId);

            if (booking == null) return false;

            booking.Status = status;

            if (status == "Cancelled")
            {
                if (booking.Room != null)
                {
                    booking.Room.IsAvailable = true;
                }
                
            }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
