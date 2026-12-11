using System.ComponentModel.DataAnnotations;
using MeetingRoomBooking.Api.Dto.Request;
using MeetingRoomBooking.Api.Dto.Response;
using MeetingRoomBooking.Api.Exceptions;
using MeetingRoomBooking.Api.Models;
using Microsoft.Extensions.Options;

namespace MeetingRoomBooking.Api.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _repository;
    private readonly IRoomRepository _roomRepository;
    private readonly IPaymentProvider _paymentProvider;
    private readonly PaymentOptions _paymentOptions;

    public BookingService(
        IBookingRepository repository,
        IRoomRepository roomRepository,
        IPaymentProvider paymentProvider,
        IOptions<PaymentOptions> paymentOptions)
    {
        _repository = repository;
        _roomRepository = roomRepository;
        _paymentProvider = paymentProvider;
        _paymentOptions = paymentOptions.Value;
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

    public async Task<BookingResponseDto> CreateAsync(BookingDto dto, int userId, CancellationToken ct)
    {
        ValidateTimeRange(dto.StartUtc, dto.EndUtc);

        var room = await _roomRepository.GetByIdAsync(dto.RoomId, ct)
                   ?? throw new NotFoundRoomException(dto.RoomId);

        await EnsureRoomAvailableAsync(dto.RoomId, dto.StartUtc, dto.EndUtc, ct);

        var booking = new Booking
        {
            RoomId = dto.RoomId,
            UserId = userId,
            Title = dto.Title,
            StartUtc = dto.StartUtc,
            EndUtc = dto.EndUtc,
            Status = BookingStatus.Confirmed
        };

        string? paymentUrl = null;

        if (room.IsPaid)
        {
            booking.Status = BookingStatus.PendingPayment;
            booking.Amount = CalculatePrice(room.PricePerHour, dto.StartUtc, dto.EndUtc);
            booking.PaymentCurrency = room.PriceCurrency;
            booking.PaymentExpiresAtUtc = DateTime.UtcNow.AddMinutes(_paymentOptions.ExpirationMinutes);
            booking.PaymentReference = Guid.NewGuid().ToString("N");

            var payment = await _paymentProvider.CreatePaymentAsync(
                new PaymentRequest(
                    booking.PaymentReference,
                    booking.Amount.Value,
                    room.PriceCurrency,
                    $"Booking '{dto.Title}' in {room.Name}"),
                ct);

            paymentUrl = payment.PaymentUrl;
        }

        var created = await _repository.CreateAsync(booking, ct);
        return BookingResponseDto.From(created, paymentUrl);
    }

    public static decimal CalculatePrice(decimal pricePerHour, DateTime startUtc, DateTime endUtc)
    {
        var hours = (decimal)(endUtc - startUtc).TotalHours;
        return Math.Round(pricePerHour * hours, 2, MidpointRounding.AwayFromZero);
    }

    public async Task<BookingResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var booking = await _repository.GetByIdAsync(id, ct);
        return booking is null ? null : BookingResponseDto.From(booking);
    }

    public async Task<BookingResponseDto?> CancelAsync(int id)
    {
        var booking = await _repository.CancelAsync(id);
        return booking is null ? null : BookingResponseDto.From(booking);
    }
}
