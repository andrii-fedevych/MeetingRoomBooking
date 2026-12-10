using MeetingRoomBooking.Api.Dto.Response;

namespace MeetingRoomBooking.Api.Services;

public interface IRoomServices
{
    Task<IReadOnlyList<BookingResponseDto>> GetForRoomOnDateAsync(int roomId, DateOnly date);
}