using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using projectapi.Dtos;
using projectapi.Services;
using System.Security.Claims;

namespace projectapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingsController : ControllerBase
    {

        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User ID not found in token");

            var booking = await _bookingService.CreateBookingAsync(dto, userId);

            if (booking == null)
                return BadRequest("Room is not available or invalid dates");

            return Ok(booking);
        }

        [HttpGet("my-bookings")]
        public async Task<IActionResult> GetMyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var bookings = await _bookingService.GetUserBookingsAsync(userId);
            return Ok(bookings);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBookingStatus(int id, UpdateBookingStatusDto dto)
        {
            if (dto.Status != "Confirmed" && dto.Status != "Cancelled")
                return BadRequest("Status must be 'Confirmed' or 'Cancelled'");

            var result = await _bookingService.UpdateBookingStatusAsync(id, dto.Status);

            if (!result)
                return NotFound("Booking not found");

            return Ok(new { message = $"Booking status updated to {dto.Status}" });
        }
   
     }
}
