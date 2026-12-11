using System.Collections;

namespace MeetingRoomBooking.Api.Models;

public enum Roles
{
    User,
    Admin
}

public class User()
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public Roles Role { get; set; } = Roles.User;
    public decimal Money { get; set; } = 0;
    public ICollection<Booking> Bookings { get; set; }
}