using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Dto.Response;

public record BookingResponseDto(
    int Id,
    int RoomId,
    string Title,
    DateTime StartUtc,
    DateTime EndUtc,
    DateTime? CancelledAtUtc,
    BookingStatus Status,
    decimal? Amount,
    Currency? PaymentCurrency,
    DateTime? PaymentExpiresAtUtc,
    string? PaymentReference,
    string? PaymentUrl)
{
    public static BookingResponseDto From(Booking booking, string? paymentUrl = null) => new(
        booking.Id,
        booking.RoomId,
        booking.Title,
        booking.StartUtc,
        booking.EndUtc,
        booking.CancelledAtUtc,
        booking.Status,
        booking.Amount,
        booking.PaymentCurrency,
        booking.PaymentExpiresAtUtc,
        booking.PaymentReference,
        paymentUrl);
}
