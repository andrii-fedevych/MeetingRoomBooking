namespace MeetingRoomBookingAPI.Dto.Request;

public record BookingDto(
    int RoomId,
    string Title,
    DateTime StartUtc,
    DateTime EndUtc
);