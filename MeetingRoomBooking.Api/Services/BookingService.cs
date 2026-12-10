using System.ComponentModel.DataAnnotations;
using MeetingRoomBooking.Api.Dto.Request;
using MeetingRoomBooking.Api.Dto.Response;
using MeetingRoomBooking.Api.Exceptions;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _repository;

    public BookingService(IBookingRepository repository)
    {
        _repository = repository;
    }

    public void ValidateTimeRange(DateTime startUtc, DateTime endUtc)
    {
        if(endUtc <= startUtc)
            throw new ValidationException("End time must be after start time.");
    }
    
    public async Task EnsureRoomAvailableAsync(int roomId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default)
    {
        if (await _repository.HasOverlapAsync(roomId, startUtc, endUtc, ct))
            throw new BookingConflictException(roomId, startUtc, endUtc);
    }

    public Task<IReadOnlyList<Booking>> GetActiveBookingsForDateAsync(int roomId, DateOnly date, CancellationToken ct = default)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);
        return _repository.GetActiveInRangeAsync(roomId, dayStart, dayEnd, ct);
    }

    public async Task<BookingResponseDto> CreateAsync(BookingDto dto, CancellationToken ct)
    {
        ValidateTimeRange(dto.StartUtc, dto.EndUtc);
        await EnsureRoomAvailableAsync(dto.RoomId, dto.StartUtc, dto.EndUtc, ct);

        var booking = new Booking
        {
            RoomId = dto.RoomId,
            Title = dto.Title,
            StartUtc = dto.StartUtc,
            EndUtc = dto.EndUtc
        };
        var created = await _repository.CreateAsync(booking, ct);
        return ToResponse(created);
    }

    public async Task<BookingResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var booking = await _repository.GetByIdAsync(id, ct);
        return booking is null ? null : ToResponse(booking);
    }

    public async Task<BookingResponseDto?> CancelAsync(int id)
    {
        var booking = await _repository.CancelAsync(id);
        return booking is null ? null : ToResponse(booking);
    }

    private static BookingResponseDto ToResponse(Booking booking) => new(
        booking.Id,
        booking.RoomId,
        booking.Title,
        booking.StartUtc,
        booking.EndUtc,
        booking.CancelledAtUtc);
}