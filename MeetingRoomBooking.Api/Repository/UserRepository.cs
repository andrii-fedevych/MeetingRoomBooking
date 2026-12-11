using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Api.Services;

public class UserRepository : IUserRepository
{
    private readonly RoomBookingDbContext _context;

    public UserRepository(RoomBookingDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, ct);
    }
}