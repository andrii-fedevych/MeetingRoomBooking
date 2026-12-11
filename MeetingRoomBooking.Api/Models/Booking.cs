using System.Text.Json.Serialization;

namespace MeetingRoomBooking.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BookingStatus { PendingPayment, Confirmed, Cancelled, PaymentFailed, Expired }

public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartUtc { get; set; } = DateTime.UtcNow;
    public DateTime EndUtc { get; set; }
    public Room Room { get; set; }
    public User User { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
    public DateTime? CancelledAtUtc { get; set; } = null;

    public decimal? Amount { get; set; }

    public Currency? PaymentCurrency { get; set; }

    public DateTime? PaymentExpiresAtUtc { get; set; }

    public string? PaymentReference { get; set; }
}
