using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using projectapi.Dtos;
using projectapi.Services;

namespace projectapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePayment(CreatePaymentDto dto)
        {
            if (dto.Method != "Cash" && dto.Method != "Card" && dto.Method != "Transfer")
                return BadRequest("Method must be 'Cash', 'Card', or 'Transfer'");

            var payment = await _paymentService.CreatePaymentAsync(dto);

            if (payment == null)
                return BadRequest("Booking not found, not confirmed, or payment already exists");

            return Ok(payment);
        }

        [HttpGet("booking/{bookingId}")]
        public async Task<IActionResult> GetPaymentByBookingId(int bookingId)
        {
            var payment = await _paymentService.GetPaymentByBookingIdAsync(bookingId);

            if (payment == null)
                return NotFound("Payment not found");

            return Ok(payment);
        }
    }
}
