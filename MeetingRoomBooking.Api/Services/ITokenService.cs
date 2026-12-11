using MeetingRoomBooking.Api.Dto.Response;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public interface ITokenService
{
    LoginResponseDto CreateToken(User user);
}