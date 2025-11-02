using projectapi.Dtos;
using projectapi.UnitsofWork;
using projectapi.Models;

namespace projectapi.Services
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RoomService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<List<RoomTypeDto>> GetAllRoomTypesAsync()
        {
            var roomTypes = await _unitOfWork.RoomTypes.GetAllAsync();

            return roomTypes.Select(rt => new RoomTypeDto
            {
                Id = rt.Id,
                Name = rt.Name,
                PricePerNight = rt.PricePerNight
            }).ToList();
        }


        public async Task<List<RoomDto>> GetAvailableRoomsAsync()
        {
            var rooms = await _unitOfWork.Rooms.FindAllAsync(r => r.IsAvailable);

            return rooms.Select(r => new RoomDto
            {
                Id = r.Id,
                RoomNumber = r.RoomNumber,
                IsAvailable = r.IsAvailable,
                RoomTypeId = r.RoomTypeId,
                RoomTypeName = r.RoomType?.Name, 
                PricePerNight = r.RoomType?.PricePerNight ?? 0
            }).ToList();
        }


        public async Task<RoomDto> GetRoomByIdAsync(int id)
        {
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);
            if (room == null) return null;

            return new RoomDto
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                IsAvailable = room.IsAvailable,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomType?.Name,
                PricePerNight = room.RoomType?.PricePerNight ?? 0
            };
        }
    }
}
