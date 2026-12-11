using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Exceptions;
using MeetingRoomBooking.Api.Services;
using MeetingRoomBooking.Api.Dto.Response;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly RoomBookingDbContext _context;
    private readonly IRoomRepository _repository;
    private readonly IRoomServices _services;

    public RoomsController(RoomBookingDbContext context, IRoomRepository repository, IRoomServices services)
    {
        _context = context;
        _repository = repository;
        _services = services;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetRooms()
    {
        var rooms = await _repository.GetAll();
        var response = rooms.Select(r => new RoomDto(r.Id, 
            r.Name, r.IsPaid, r.PriceCurrency, r.PricePerHour)).ToList();
        return Ok(response);
    }
    
    [HttpGet("{roomId:int}/bookings")]
    public async Task<IActionResult> GetBookings(int roomId, [FromQuery] DateOnly date)
    {
        try
        {
            var response = await _services.GetForRoomOnDateAsync(roomId, date);
            return Ok(response);
        }
        catch (NotFoundRoomException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}