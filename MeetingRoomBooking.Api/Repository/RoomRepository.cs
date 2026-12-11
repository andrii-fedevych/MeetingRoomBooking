using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Api.Services;

public class RoomRepository : IRoomRepository
{
    private readonly RoomBookingDbContext _context;

    public RoomRepository(RoomBookingDbContext context)
    {
        _context = context;
    }

    public async Task<List<Room>> GetAll()
    {
        return await _context.Rooms.ToListAsync();
    }

    public List<Room> GetActiveBooking(int id, string date)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> IsRoomById(int id)
    {
        return await _context.Rooms.AnyAsync(r => r.Id == id);
    }

    public Task<Room?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Rooms.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, ct);
    }
}
