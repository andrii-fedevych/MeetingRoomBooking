using MeetingRoomBooking.Api.Exceptions;
using MeetingRoomBooking.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace MeetingRoomBooking.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly PaymentOptions _paymentOptions;

    public PaymentsController(IPaymentService paymentService, IOptions<PaymentOptions> paymentOptions)
    {
        _paymentService = paymentService;
        _paymentOptions = paymentOptions.Value;
    }

    [HttpPost("mock/{reference}/simulate")]
    public async Task<IActionResult> SimulateMockPayment(string reference, [FromQuery] bool success, CancellationToken ct)
    {
        if (_paymentOptions.Provider != "Mock")
            return NotFound();

        try
        {
            var status = await _paymentService.HandlePaymentResultAsync(reference, success, ct);
            return Ok(new { reference, status });
        }
        catch (PaymentNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
