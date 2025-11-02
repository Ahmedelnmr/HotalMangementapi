// Services/IRoomService.cs
using projectapi.Dtos;

namespace projectapi.Services
{
    public interface IBookingService
    {
        Task<BookingDto> CreateBookingAsync(CreateBookingDto dto, string userId);
        Task<List<BookingDto>> GetUserBookingsAsync(string userId);
        Task<List<BookingDto>> GetAllBookingsAsync();
        Task<bool> UpdateBookingStatusAsync(int bookingId, string status);
    }
}
