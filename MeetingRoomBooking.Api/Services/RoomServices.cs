using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Dto.Response;
using MeetingRoomBooking.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Api.Services;

public class RoomServices : IRoomServices
{
    private readonly RoomBookingDbContext _context;
    private readonly IRoomRepository _repository;

    public RoomServices(RoomBookingDbContext context, IRoomRepository repository)
    {
        _context = context;
        _repository = repository;
    }
    
    public async Task<IReadOnlyList<BookingResponseDto>> GetForRoomOnDateAsync(int id, DateOnly date)
    {
        var roomById = await _context.Rooms.AnyAsync(r => r.Id == id);

        if (!roomById)
            throw new NotFoundRoomException(id);

        var dayStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);

        return await _context.Booking
            .AsNoTracking()
            .Where(b => b.RoomId == id && b.CancelledAtUtc == null && b.StartUtc < dayEnd && b.EndUtc > dayStart)
            .OrderBy(b => b.StartUtc)
            .Select(b => new BookingResponseDto(
                b.Id,
                b.RoomId,
                b.Title,
                b.StartUtc,
                b.EndUtc,
                b.CancelledAtUtc))
            .ToListAsync();
    }
}