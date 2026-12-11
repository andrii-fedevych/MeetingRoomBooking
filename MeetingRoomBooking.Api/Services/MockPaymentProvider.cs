namespace MeetingRoomBooking.Api.Services;

public class MockPaymentProvider : IPaymentProvider
{
    public Task<PaymentInitResult> CreatePaymentAsync(PaymentRequest request, CancellationToken ct = default)
    {
        var url = $"https://mock-pay.local/pay/{request.Reference}";
        return Task.FromResult(new PaymentInitResult(url));
    }
}
