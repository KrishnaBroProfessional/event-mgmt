namespace EventMgmt.Api.Models;

public class Booking
{
    public int BookingId { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int EventId { get; set; }
    public Event? Event { get; set; }
    public DateTime BookedAtUtc { get; set; } = DateTime.UtcNow;
    public int Tickets { get; set; } = 1;
}
