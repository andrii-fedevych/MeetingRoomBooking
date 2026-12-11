using MeetingRoomBooking.Api.Dto.Response;
using MeetingRoomBooking.Api.Exceptions;

namespace MeetingRoomBooking.Api.Services;

public class RoomServices : IRoomServices
{
    private readonly IRoomRepository _roomRepository;
    private readonly IBookingRepository _bookingRepository;

    public RoomServices(IRoomRepository roomRepository, IBookingRepository bookingRepository)
    {
        _roomRepository = roomRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<IReadOnlyList<BookingResponseDto>> GetForRoomOnDateAsync(int id, DateOnly date)
    {
        if (!await _roomRepository.IsRoomById(id))
            throw new NotFoundRoomException(id);

        var dayStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);

        var bookings = await _bookingRepository.GetActiveInRangeAsync(id, dayStart, dayEnd);

        return bookings.Select(b => BookingResponseDto.From(b)).ToList();
    }
}
