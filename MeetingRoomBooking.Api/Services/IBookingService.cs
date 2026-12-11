using MeetingRoomBooking.Api.Dto.Request;
using MeetingRoomBooking.Api.Dto.Response;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public interface IBookingService
{
    void ValidateTimeRange(DateTime startUtc, DateTime endUtc);
    Task EnsureRoomAvailableAsync(int roomId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetActiveBookingsForDateAsync(int roomId, DateOnly date, CancellationToken ct = default);
    Task<BookingResponseDto> CreateAsync(BookingDto dto, int userId, CancellationToken ct);
    Task<BookingResponseDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<BookingResponseDto?> CancelAsync(int id);
}
