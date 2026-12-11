namespace MeetingRoomBooking.Api.Models;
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
}