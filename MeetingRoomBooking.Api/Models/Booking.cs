namespace MeetingRoomBooking.Api.Models;

public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartUtc { get; set; } = DateTime.UtcNow;
    public DateTime EndUtc { get; set; }
    public Room Room { get; set; }
    public DateTime? CancelledAtUtc { get; set; } = null;
}