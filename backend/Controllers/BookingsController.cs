using System.Security.Claims;
using EventMgmt.Api.Data;
using EventMgmt.Api.DTOs;
using EventMgmt.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMgmt.Api.Controllers;

[ApiController]
[Authorize]
[Route("bookings")]
public class BookingsController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> Create(CreateBookingRequest request)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }

        if (request.Tickets < 1)
        {
            return BadRequest("Tickets must be at least 1.");
        }

        var itemEvent = await db.Events
            .Include(x => x.Bookings)
            .FirstOrDefaultAsync(x => x.EventId == request.EventId);

        if (itemEvent is null)
        {
            return NotFound("Event not found.");
        }

        var existing = await db.Bookings.AnyAsync(x => x.UserId == userId && x.EventId == request.EventId);
        if (existing)
        {
            return Conflict("You already booked this event.");
        }

        var reserved = itemEvent.Bookings.Sum(x => x.Tickets);
        if (reserved + request.Tickets > itemEvent.Capacity)
        {
            return BadRequest("Not enough seats available.");
        }

        var booking = new Booking
        {
            UserId = userId,
            EventId = request.EventId,
            Tickets = request.Tickets,
            BookedAtUtc = DateTime.UtcNow
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        var response = new
        {
            booking.BookingId,
            booking.Tickets,
            booking.BookedAtUtc,
            booking.EventId,
            booking.UserId
        };

        return Ok(response);
    }

    [HttpGet("my")]
    public async Task<ActionResult> MyBookings()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Unauthorized();
        }

        var bookings = await db.Bookings
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Include(x => x.Event)
            .OrderByDescending(x => x.BookedAtUtc)
            .Select(x => new
            {
                x.BookingId,
                x.Tickets,
                x.BookedAtUtc,
                Event = new
                {
                    x.Event!.EventId,
                    x.Event.Title,
                    x.Event.Date,
                    x.Event.Location
                }
            })
            .ToListAsync();

        return Ok(bookings);
    }
}
