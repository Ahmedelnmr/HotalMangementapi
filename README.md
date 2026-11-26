# Hotel Management API

A REST API for hotel room booking. Guests register, browse available rooms, book a stay and pay. Admins confirm or cancel bookings.

## Features

- **Auth**: register and login with JWT bearer tokens (ASP.NET Core Identity), Admin role.
- **Rooms**: list room types, list available rooms, get a room by id (public endpoints).
- **Bookings** (login required): create a booking with check-in and check-out dates (rejected if the room is unavailable or dates are invalid), list your own bookings.
- **Admin only**: list all bookings, set a booking status to `Confirmed` or `Cancelled`.
- **Payments**: one payment per booking (amount, date, method).
- Swagger UI with JWT authorization.

## Endpoints

| Method | Route | Access |
| --- | --- | --- |
| GET | `/api/rooms/types` | Public |
| GET | `/api/rooms/available` | Public |
| GET | `/api/rooms/{id}` | Public |
| POST | `/api/bookings` | User |
| GET | `/api/bookings/my-bookings` | User |
| GET | `/api/bookings/all` | Admin |
| PUT | `/api/bookings/{id}/status` | Admin |

## Tech stack

- C# on .NET, ASP.NET Core Web API
- Entity Framework Core with SQL Server
- ASP.NET Core Identity + JWT
- Swagger (Swashbuckle)
- Repository, Unit of Work and service-layer patterns

## Data model

`Room` (number, type, availability) belongs to a `RoomType`. A `Booking` links a user to a room with dates, total price and status. A `Payment` belongs to one booking.

## Getting started

Prerequisites: .NET SDK and SQL Server.

```bash
git clone https://github.com/Ahmedelnmr/HotalMangementapi.git
cd HotalMangementapi
# set ConnectionStrings:DefaultConnection and the jwt Key, Issuer and Audience in projectapi/appsettings.json
dotnet ef database update --project projectapi
dotnet run --project projectapi
```

Then open `/swagger`.

## Author

Ahmed Elnmr, https://github.com/Ahmedelnmr
