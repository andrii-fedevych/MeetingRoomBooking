using System.Net;
using System.Net.Http.Json;
using MeetingRoomBooking.Api.Dto.Response;
using MeetingRoomBooking.Api.Models;
using MeetingRoomBooking.Api.Services;

namespace MeetingRoomBooking;

public class PaymentApiTests : IDisposable
{
    private const int FreeRoomId = 1;
    private const int PaidRoomId = 2;

    private readonly ApiFactory _factory = new();
    private readonly HttpClient _http;

    private static readonly DateTime Day = new(2027, 1, 15, 0, 0, 0, DateTimeKind.Utc);

    public PaymentApiTests()
    {
        _http = _factory.CreateClient();
    }

    private Task<HttpResponseMessage> CreateBooking(int roomId, int startHour, int endHour) =>
        _http.PostAsJsonAsync("/api/bookings", new
        {
            roomId,
            title = "Test meeting",
            startUtc = Day.AddHours(startHour),
            endUtc = Day.AddHours(endHour)
        });

    private async Task<BookingResponseDto> CreatePaidBooking(int startHour = 10, int endHour = 12)
    {
        var response = await CreateBooking(PaidRoomId, startHour, endHour);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<BookingResponseDto>())!;
    }

    private Task<HttpResponseMessage> SimulatePayment(string reference, bool success) =>
        _http.PostAsync($"/api/payments/mock/{reference}/simulate?success={success}", null);

    private async Task<BookingResponseDto> GetBooking(int id) =>
        (await _http.GetFromJsonAsync<BookingResponseDto>($"/api/bookings/{id}"))!;

    [Fact]
    public async Task FreeRoom_IsConfirmedImmediately_WithoutPayment()
    {
        var response = await CreateBooking(FreeRoomId, 10, 11);
        var booking = await response.Content.ReadFromJsonAsync<BookingResponseDto>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(BookingStatus.Confirmed, booking!.Status);
        Assert.Null(booking.Amount);
        Assert.Null(booking.PaymentUrl);
    }

    [Fact]
    public async Task PaidRoom_CreatesPendingBooking_WithAmountAndPaymentUrl()
    {
        var booking = await CreatePaidBooking(startHour: 10, endHour: 12);

        Assert.Equal(BookingStatus.PendingPayment, booking.Status);
        Assert.Equal(40m, booking.Amount);
        Assert.Equal(Currency.EUR, booking.PaymentCurrency);
        Assert.False(string.IsNullOrEmpty(booking.PaymentReference));
        Assert.False(string.IsNullOrEmpty(booking.PaymentUrl));
        Assert.NotNull(booking.PaymentExpiresAtUtc);
    }

    [Fact]
    public async Task PendingBooking_BlocksSlot()
    {
        await CreatePaidBooking(10, 12);

        var overlapping = await CreateBooking(PaidRoomId, 11, 13);

        Assert.Equal(HttpStatusCode.Conflict, overlapping.StatusCode);
    }

    [Fact]
    public async Task PaymentSuccess_ConfirmsBooking()
    {
        var booking = await CreatePaidBooking();

        var result = await SimulatePayment(booking.PaymentReference!, success: true);

        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        Assert.Equal(BookingStatus.Confirmed, (await GetBooking(booking.Id)).Status);
    }

    [Fact]
    public async Task PaymentFailure_MarksBookingFailed_AndFreesSlot()
    {
        var booking = await CreatePaidBooking(10, 12);

        await SimulatePayment(booking.PaymentReference!, success: false);

        Assert.Equal(BookingStatus.PaymentFailed, (await GetBooking(booking.Id)).Status);

        var again = await CreateBooking(PaidRoomId, 10, 12);
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
    }

    [Fact]
    public async Task DuplicateNotifications_AreIgnored()
    {
        var booking = await CreatePaidBooking();

        var first = await SimulatePayment(booking.PaymentReference!, success: true);
        var duplicate = await SimulatePayment(booking.PaymentReference!, success: true);
        var lateFailure = await SimulatePayment(booking.PaymentReference!, success: false);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lateFailure.StatusCode);
        Assert.Equal(BookingStatus.Confirmed, (await GetBooking(booking.Id)).Status);
    }

    [Fact]
    public async Task UnknownPaymentReference_ReturnsNotFound()
    {
        var result = await SimulatePayment("does-not-exist", success: true);

        Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
    }

    [Theory]
    [InlineData(20, 2.0, 40)]
    [InlineData(20, 1.5, 30)]
    [InlineData(15, 0.25, 3.75)]
    public void CalculatePrice_MultipliesHourlyPriceByDuration(double pricePerHour, double hours, double expected)
    {
        var start = Day.AddHours(10);
        var end = start.AddHours(hours);

        Assert.Equal((decimal)expected, BookingService.CalculatePrice((decimal)pricePerHour, start, end));
    }

    public void Dispose()
    {
        _factory.Dispose();
        _http.Dispose();
    }
}
