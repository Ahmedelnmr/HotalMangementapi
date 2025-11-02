using Microsoft.AspNetCore.Identity;

namespace projectapi.Models
{
    public class ApplicationUser:IdentityUser
    {
        public ICollection<Booking> Bookings
        {
            get; set;
        }
    }
}
