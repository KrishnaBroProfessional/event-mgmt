namespace EventMgmt.Api.Tests;

public record AuthResponseDto(string Token, string Username, string Role);
public record EventResponseDto(int EventId, string Title, DateTime Date, string Location, string Description, int Capacity);
public record BookingResponseDto(int BookingId, int Tickets, DateTime BookedAtUtc);
