using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public record PaymentRequest(string Reference, decimal Amount, Currency Currency, string Description);

public record PaymentInitResult(string PaymentUrl);

public interface IPaymentProvider
{
    Task<PaymentInitResult> CreatePaymentAsync(PaymentRequest request, CancellationToken ct = default);
}
