using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public interface IRoomRepository
{
    public Task<List<Room>> GetAll();
    public List<Room> GetActiveBooking(int id, string date);
    public Task<bool> IsRoomById(int id);
    public Task<Room?> GetByIdAsync(int id, CancellationToken ct = default);
}
