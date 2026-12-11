using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoomBooking.Api.Services;

public class BookingRepository : IBookingRepository
{
    private readonly RoomBookingDbContext _context;

    public BookingRepository(RoomBookingDbContext context)
    {
        _context = context;
    }

    public Task<List<Booking>> GetAllAsync(CancellationToken ct = default)
    {
        return _context.Booking.AsNoTracking().ToListAsync(ct);
    }

    public Task<Booking?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Booking.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task<Booking> CreateAsync(Booking booking, CancellationToken ct = default)
    {
        _context.Booking.Add(booking);
        await _context.SaveChangesAsync(ct);
        return booking;
    }

    public async Task<bool> HasOverlapAsync(int roomId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default)
    {
        return await _context.Booking
            .Where(BookingQueries.OccupiesSlot(DateTime.UtcNow))
            .AnyAsync(existing =>
                existing.RoomId == roomId &&
                existing.StartUtc < endUtc &&
                existing.EndUtc > startUtc, ct);
    }

    public async Task<IReadOnlyList<Booking>> GetActiveInRangeAsync(int roomId, DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        return await _context.Booking
            .AsNoTracking()
            .Where(BookingQueries.OccupiesSlot(DateTime.UtcNow))
            .Where(existing =>
                existing.RoomId == roomId &&
                existing.StartUtc < toUtc &&
                existing.EndUtc > fromUtc)
            .OrderBy(existing => existing.StartUtc)
            .ToListAsync(ct);
    }

    public async Task<Booking?> CancelAsync(int id)
    {
        var booking = await _context.Booking.FirstOrDefaultAsync(x => x.Id == id);

        if (booking is null)
            return null;

        if (booking.Status is BookingStatus.Confirmed or BookingStatus.PendingPayment)
        {
            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAtUtc = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return booking;
    }

    public Task<Booking?> GetByPaymentReferenceAsync(string reference, CancellationToken ct = default)
    {
        return _context.Booking.FirstOrDefaultAsync(b => b.PaymentReference == reference, ct);
    }

    public Task<int> ExpirePendingPaymentsAsync(DateTime nowUtc, CancellationToken ct = default)
    {
        return _context.Booking
            .Where(b => b.Status == BookingStatus.PendingPayment && b.PaymentExpiresAtUtc <= nowUtc)
            .ExecuteUpdateAsync(s => s.SetProperty(b => b.Status, BookingStatus.Expired), ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }
}
