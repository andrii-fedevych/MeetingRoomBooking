using System.ComponentModel.DataAnnotations;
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
    private readonly IBookingService _bookingService;
    private readonly IPaymentService _paymentService;

    public BookingController(IBookingService bookingService, IPaymentService paymentService)
    {
        _bookingService = bookingService;
        _paymentService = paymentService;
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
