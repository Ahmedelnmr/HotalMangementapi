namespace projectapi.Models
{
    public class RoomType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal PricePerNight { get; set; }
        public ICollection<Room> Rooms { get; set; }
    }
}
