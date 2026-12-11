using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Services;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
}