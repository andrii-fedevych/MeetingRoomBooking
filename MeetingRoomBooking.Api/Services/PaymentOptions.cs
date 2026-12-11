namespace MeetingRoomBooking.Api.Services;

public class PaymentOptions
{
    public const string SectionName = "Payment";

    public string Provider { get; set; } = "Mock";

    public int ExpirationMinutes { get; set; } = 15;
}
