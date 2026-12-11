using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Dto.Response;

public record RoomDto(int Id, string Name, bool isPaid, Currency PriceCurrency, decimal PricePerHour);