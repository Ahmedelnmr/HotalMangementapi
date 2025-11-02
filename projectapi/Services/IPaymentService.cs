// Services/IRoomService.cs
using projectapi.Dtos;

namespace projectapi.Services
{
    public interface IPaymentService
    {
        Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto dto);
        Task<PaymentDto> GetPaymentByBookingIdAsync(int bookingId);
    }
}

