using System.ComponentModel.DataAnnotations;
using MeetingRoomBookingAPI.Dto.Request;
using MeetingRoomBookingAPI.Dto.Response;
using MeetingRoomBookingAPI.Exceptions;
using MeetingRoomBookingAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBookingAPI.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingController : ControllerBase
{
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
            var booking = await _bookingService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { error = ex.Message });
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
}
