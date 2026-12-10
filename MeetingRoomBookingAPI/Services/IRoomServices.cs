using MeetingRoomBookingAPI.Dto.Response;

namespace MeetingRoomBookingAPI.Services;

public interface IRoomServices
{
    Task<IReadOnlyList<BookingResponseDto>> GetForRoomOnDateAsync(int roomId, DateOnly date);
}