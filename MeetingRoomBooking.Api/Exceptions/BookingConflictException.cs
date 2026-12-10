namespace MeetingRoomBooking.Api.Exceptions;

public class BookingConflictException : Exception
{
    public BookingConflictException(int roomId, DateTime start, DateTime end) : base(
        $"Room {roomId} is already booked between {start:u} and {end:u}.")
    {
    }
}