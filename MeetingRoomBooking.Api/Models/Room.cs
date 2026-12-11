using System.Text.Json.Serialization;

namespace MeetingRoomBooking.Api.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Currency
{
    UAH,
    USD,
    PLN,
    EUR
}
public class Room
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsPaid { get; set; }
    public decimal PricePerHour { get; set; }
    public Currency PriceCurrency { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
