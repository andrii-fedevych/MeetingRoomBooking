namespace MeetingRoomBooking.Api.Dto.Request;

public record UserDto(
    int Id,
    string FirstName,
    string LastName,
    string Email
);