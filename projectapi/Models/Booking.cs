namespace projectapi.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string UserId { get; set; }  
        public int RoomId { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } 

        public ApplicationUser User { get; set; }
        public Room Room { get; set; }
        public Payment Payment { get; set; }
    }
}
