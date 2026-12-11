namespace MeetingRoomBooking.Api.Exceptions;

public class PaymentNotFoundException : Exception
{
    public PaymentNotFoundException(string reference) : base(
        $"Payment '{reference}' is not found.")
    {
    }
}
