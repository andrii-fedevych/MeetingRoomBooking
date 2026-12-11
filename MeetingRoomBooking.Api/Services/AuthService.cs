using System.Security.Cryptography;
using System.Text;

namespace MeetingRoomBooking.Api.Services;

public class AuthService : IAuthService
{
    private static bool VerifyPassword(string password, string passwordHash)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password))).ToLowerInvariant();
        return hash == passwordHash;
    }
}