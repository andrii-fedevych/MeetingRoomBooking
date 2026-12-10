namespace MeetingRoomBooking.Api.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}