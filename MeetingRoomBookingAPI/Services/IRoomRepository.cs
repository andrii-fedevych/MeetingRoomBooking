using MeetingRoomBookingAPI.Models;

namespace MeetingRoomBookingAPI.Services;

public interface IRoomRepository
{
    public Task<List<Room>> GetAll();
    public List<Room> GetActiveBooking(int id, string date);
    public Task<bool> IsRoomById(int id);
}