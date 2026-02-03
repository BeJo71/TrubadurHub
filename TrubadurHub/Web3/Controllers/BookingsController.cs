using Application.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web3.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController : ControllerBase
{
    private readonly IBookingRepository _bookings;
    private readonly IBookingNotifier _notifier;

    public BookingsController(IBookingRepository bookings, IBookingNotifier notifier)
    {
        _bookings = bookings;
        _notifier = notifier;
    }

    public sealed record CreateBookingDto(
        string ContactName,
        string Email,
        string Message,
        DateTime RequestedDateLocal 
    );

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] CreateBookingDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.ContactName)) return BadRequest("ContactName required");
        if (string.IsNullOrWhiteSpace(dto.Email)) return BadRequest("Email required");

        
        var local = DateTime.SpecifyKind(dto.RequestedDateLocal, DateTimeKind.Local);
        var requestedUtc = local.ToUniversalTime();

        var req = new BookingRequest(dto.ContactName.Trim(), dto.Email.Trim(), dto.Message?.Trim() ?? "", requestedUtc);

        var id = await _bookings.AddAsync(req, ct);

        
        await _notifier.NotifyAsync(req, ct);

        return Ok(new { ok = true, id });
    }

    // ADMIN: lista
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> List([FromQuery] bool includeHandled = false, CancellationToken ct = default)
    {
        var items = await _bookings.ListAsync(includeHandled, ct);

        var dto = items
            .OrderByDescending(x => x.Id)
            .Select(x => new
            {
                x.Id,
                x.ContactName,
                x.Email,
                x.Message,
                x.RequestedDateUtc,
                x.IsHandled
            });

        return Ok(dto);
    }

    // ADMIN: markera hanterad
    [HttpPost("{id:int}/handled")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> MarkHandled(int id, CancellationToken ct)
    {
        await _bookings.MarkHandledAsync(id, ct);
        return Ok(new { ok = true });
    }

    // ADMIN: delete
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _bookings.DeleteAsync(id, ct);
        return Ok(new { ok = true });
    }
}

