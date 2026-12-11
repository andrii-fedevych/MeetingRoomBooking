using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllAsync(CancellationToken ct = default);
    Task<Booking?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Booking> CreateAsync(Booking booking, CancellationToken ct = default);
    Task<bool> HasOverlapAsync(int roomId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetActiveInRangeAsync(int roomId, DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
    Task<Booking?> CancelAsync(int id);

    Task<Booking?> GetByPaymentReferenceAsync(string reference, CancellationToken ct = default);

    Task<int> ExpirePendingPaymentsAsync(DateTime nowUtc, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
