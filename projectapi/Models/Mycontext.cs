using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace projectapi.Models
{
    public class Mycontext:IdentityDbContext<ApplicationUser>
    {
        public Mycontext()
        {
                   
        }
        public Mycontext(DbContextOptions options) :base(options)
        {
                
        }
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 🔹 RoomType ↔ Room (One-to-Many)
            builder.Entity<Room>()
                .HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 User ↔ Booking (One-to-Many)
            builder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Room ↔ Booking (One-to-Many)
            builder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔹 Booking ↔ Payment (One-to-One)
            builder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<RoomType>().HasData(
              new RoomType { Id = 1, Name = "Single", PricePerNight = 100m },
              new RoomType { Id = 2, Name = "Double", PricePerNight = 150m },
              new RoomType { Id = 3, Name = "Suite", PricePerNight = 300m },
              new RoomType { Id = 4, Name = "Deluxe", PricePerNight = 250m }
          );

            // 2. Seed Rooms
            builder.Entity<Room>().HasData(
                new Room { Id = 1, RoomNumber = "101", RoomTypeId = 1, IsAvailable = true },
                new Room { Id = 2, RoomNumber = "102", RoomTypeId = 1, IsAvailable = true },
                new Room { Id = 3, RoomNumber = "103", RoomTypeId = 1, IsAvailable = true },
                new Room { Id = 4, RoomNumber = "201", RoomTypeId = 2, IsAvailable = true },
                new Room { Id = 5, RoomNumber = "202", RoomTypeId = 2, IsAvailable = true },
                new Room { Id = 6, RoomNumber = "203", RoomTypeId = 2, IsAvailable = true },
                new Room { Id = 7, RoomNumber = "301", RoomTypeId = 3, IsAvailable = true },
                new Room { Id = 8, RoomNumber = "302", RoomTypeId = 3, IsAvailable = true },
                new Room { Id = 9, RoomNumber = "401", RoomTypeId = 4, IsAvailable = true },
                new Room { Id = 10, RoomNumber = "402", RoomTypeId = 4, IsAvailable = true }
            );

        }
    }
}
