using MeetingRoomBooking.Api.Dto.Response;
using MeetingRoomBooking.Api.Models;
using Microsoft.Extensions.Options;

namespace MeetingRoomBooking.Api.Services;

public class JwtTokenService : ITokenService
{
    private readonly JwtOptions _options;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public LoginResponseDto CreateToken(User user)
    {
        throw new NotImplementedException();
    }
}