namespace MeetingRoomBooking.Api.Dto.Response;

public record BookingResponseDto(
    int Id,
    int RoomId,
    string Title,
    DateTime StartUtc,
    DateTime EndUtc,
    DateTime? CancelledAtUtc);
