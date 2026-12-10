using System.Net;
using System.Net.Http.Json;
using MeetingRoomBooking.Api.Dto.Response;

namespace MeetingRoomBooking;

public class BookingApiTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _http;
    
    private static readonly DateTime Day = new(2027, 1, 15, 0, 0, 0, DateTimeKind.Utc);

    public BookingApiTests()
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
    
    [Fact]
    public async Task GetRooms_ReturnsSeededRooms()
    {
        var rooms = await _http.GetFromJsonAsync<List<RoomDto>>("/api/rooms");

        Assert.NotNull(rooms);
        Assert.True(rooms.Count >= 2);
    }

    [Fact]
    public async Task CreateBooking_EndBeforeStart_ReturnsBadRequest()
    {
        var response = await CreateBooking(roomId: 1, startHour: 12, endHour: 11);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateBooking_RespectsOverlapRules()
    {
        var first = await CreateBooking(1, 10, 11);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        
        var overlapping = await CreateBooking(1, 10, 12);
        Assert.Equal(HttpStatusCode.Conflict, overlapping.StatusCode);
        
        var adjacent = await CreateBooking(1, 11, 12);
        Assert.Equal(HttpStatusCode.Created, adjacent.StatusCode);
    }

    [Fact]
    public async Task CancelBooking_FreesSlot_AndHidesItFromSchedule()
    {
        var created = await CreateBooking(1, 10, 11);
        var booking = await created.Content.ReadFromJsonAsync<BookingResponseDto>();
        
        Assert.NotNull(booking);
        Assert.Null(booking.CancelledAtUtc);

        var cancel = await _http.PostAsync($"/api/bookings/{booking.Id}/cancel", null);
        Assert.True(cancel.IsSuccessStatusCode);
        
        var cancelled = await _http.GetFromJsonAsync<BookingResponseDto>($"/api/bookings/{booking.Id}");
        Assert.NotNull(cancelled);
        Assert.NotNull(cancelled.CancelledAtUtc);

        var schedule = await _http.GetFromJsonAsync<List<BookingResponseDto>>(
            $"/api/rooms/1/bookings?date={Day:yyyy-MM-dd}");
        Assert.Empty(schedule!);
       
        var again = await CreateBooking(1, 10, 11);
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
    }
    public void Dispose()
    {
        _factory.Dispose();
        _http.Dispose();
    }
}