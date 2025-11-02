using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using projectapi.Services;

namespace projectapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {

        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet("types")]
        public async Task<IActionResult> GetRoomTypes()
        {
            var roomTypes = await _roomService.GetAllRoomTypesAsync();
            return Ok(roomTypes);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableRooms()
        {
            var rooms = await _roomService.GetAvailableRoomsAsync();
            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomById(int id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null)
                return NotFound("Room not found");

            return Ok(room);
        }
    }
}
