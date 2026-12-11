using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MeetingRoomBooking.Api.Dto.Request;
using MeetingRoomBooking.Api.Exceptions;
using MeetingRoomBooking.Api.Services;
using MeetingRoomBooking.Api.Dto.Response;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingController : ControllerBase
{
    private const int DefaultTestUserId = 2;

    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<IActionResult> CreatedBooking(BookingDto dto, CancellationToken ct)
    {
        try
        {
            var booking = await _bookingService.CreateAsync(dto, CurrentUserId(), ct);
            return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (NotFoundRoomException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (BookingConflictException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var booking = await _bookingService.GetByIdAsync(id, ct);
        return booking is null ? NotFound() : Ok(booking);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var booking = await _bookingService.CancelAsync(id);
        return booking is null ? NotFound() : Ok(booking);
    }

    private int CurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out var id) ? id : DefaultTestUserId;
    }
}
