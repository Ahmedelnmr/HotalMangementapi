namespace projectapi.Dtos
{
    public class BookingDto
    {
             public int Id { get; set; }
        public string UserName { get; set; }
        public string RoomNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
    }
}
