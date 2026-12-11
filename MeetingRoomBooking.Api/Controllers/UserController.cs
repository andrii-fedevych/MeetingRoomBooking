using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // [Authorize(Roles = "Admin")]
        // [HttpGet("users")]
        // public IActionResult AdminEndpoint()
        // {
        //     
        // }
    }
}
