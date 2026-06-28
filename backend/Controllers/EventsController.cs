using EventMgmt.Api.Data;
using EventMgmt.Api.DTOs;
using EventMgmt.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMgmt.Api.Controllers;

[ApiController]
[Route("events")]
public class EventsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Event>>> GetAll(
        [FromQuery] string? q,
        [FromQuery] string? location,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var query = db.Events.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(x => x.Title.Contains(q) || x.Description.Contains(q));
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(x => x.Location.Contains(location));
        }

        if (fromDate.HasValue)
        {
            query = query.Where(x => x.Date >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(x => x.Date <= toDate.Value);
        }

        var events = await query.OrderBy(x => x.Date).ToListAsync();
        return Ok(events);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Event>> GetById(int id)
    {
        var item = await db.Events.AsNoTracking().FirstOrDefaultAsync(x => x.EventId == id);
        return item is null ? NotFound() : Ok(item);
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPost]
    public async Task<ActionResult<Event>> Create(EventUpsertRequest request)
    {
        var item = new Event
        {
            Title = request.Title,
            Date = request.Date,
            Location = request.Location,
            Description = request.Description,
            Capacity = request.Capacity
        };

        db.Events.Add(item);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.EventId }, item);
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Event>> Update(int id, EventUpsertRequest request)
    {
        var item = await db.Events.FirstOrDefaultAsync(x => x.EventId == id);
        if (item is null)
        {
            return NotFound();
        }

        item.Title = request.Title;
        item.Date = request.Date;
        item.Location = request.Location;
        item.Description = request.Description;
        item.Capacity = request.Capacity;

        await db.SaveChangesAsync();
        return Ok(item);
    }

    [Authorize(Roles = "Admin,Organizer")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var item = await db.Events.FirstOrDefaultAsync(x => x.EventId == id);
        if (item is null)
        {
            return NotFound();
        }

        db.Events.Remove(item);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
