using projectapi.Dtos;
using projectapi.Models;
using projectapi.UnitsofWork;

namespace projectapi.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto dto)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(dto.BookingId);

            if (booking == null || booking.Status != "Confirmed")
                return null;

            var existingPayment = (await _unitOfWork.Payments.FindAllAsync(p => p.BookingId == dto.BookingId)).FirstOrDefault();
            if (existingPayment != null) return null;

            var payment = new Payment
            {
                BookingId = dto.BookingId,
                Amount = booking.TotalPrice,
                Method = dto.Method,
                PaymentDate = DateTime.Now
            };

            await _unitOfWork.Payments.AddAsync(payment);
            await _unitOfWork.SaveChangesAsync();

            return new PaymentDto
            {
                Id = payment.Id,
                BookingId = payment.BookingId,
                Amount = payment.Amount,
                Method = payment.Method,
                PaymentDate = payment.PaymentDate
            };
        }

        public async Task<PaymentDto> GetPaymentByBookingIdAsync(int bookingId)
        {
            var payment = (await _unitOfWork.Payments.FindAllAsync(p => p.BookingId == bookingId)).FirstOrDefault();
            if (payment == null) return null;

            return new PaymentDto
            {
                Id = payment.Id,
                BookingId = payment.BookingId,
                Amount = payment.Amount,
                Method = payment.Method,
                PaymentDate = payment.PaymentDate
            };
        }
    }
}
