namespace MeetingRoomBooking.Api.Dto.Response;

public record LoginResponseDto(string Token, DateTime ExpiresAtUtc);