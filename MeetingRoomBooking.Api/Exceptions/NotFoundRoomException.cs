namespace MeetingRoomBooking.Api.Exceptions;

public class NotFoundRoomException : Exception
{
    public NotFoundRoomException(int roomId) : base(
        $"Room {roomId} is not found")
    {
    }
}