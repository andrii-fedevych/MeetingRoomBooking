using System.Linq.Expressions;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public static class BookingQueries
{
    public static Expression<Func<Booking, bool>> OccupiesSlot(DateTime nowUtc) =>
        b => b.Status == BookingStatus.Confirmed ||
             (b.Status == BookingStatus.PendingPayment && b.PaymentExpiresAtUtc > nowUtc);
}
