using MeetingRoomBooking.Api.Exceptions;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public class PaymentService : IPaymentService
{
    private readonly IBookingRepository _repository;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(IBookingRepository repository, ILogger<PaymentService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<BookingStatus> HandlePaymentResultAsync(string reference, bool success, CancellationToken ct = default)
    {
        var booking = await _repository.GetByPaymentReferenceAsync(reference, ct)
                      ?? throw new PaymentNotFoundException(reference);

        if (booking.Status != BookingStatus.PendingPayment)
        {
            if (success && booking.Status != BookingStatus.Confirmed)
            {
                _logger.LogWarning(
                    "Payment {Reference} succeeded, but booking {BookingId} is {Status}. Refund is required.",
                    reference, booking.Id, booking.Status);
            }
            else
            {
                _logger.LogInformation(
                    "Duplicate notification for payment {Reference} ignored. Booking {BookingId} is already {Status}.",
                    reference, booking.Id, booking.Status);
            }
            return booking.Status;
        }

        if (booking.PaymentExpiresAtUtc <= DateTime.UtcNow)
        {
            booking.Status = BookingStatus.Expired;
            if (success)
            {
                _logger.LogWarning(
                    "Payment {Reference} succeeded after booking {BookingId} expired. Refund is required.",
                    reference, booking.Id);
            }
        }
        else
        {
            booking.Status = success ? BookingStatus.Confirmed : BookingStatus.PaymentFailed;
        }

        await _repository.SaveChangesAsync(ct);
        return booking.Status;
    }
}
