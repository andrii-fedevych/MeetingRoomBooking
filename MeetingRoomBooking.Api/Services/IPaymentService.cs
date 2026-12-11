using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public interface IPaymentService
{
    Task<BookingStatus> HandlePaymentResultAsync(string reference, bool success, CancellationToken ct = default);
}
