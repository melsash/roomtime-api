using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;

namespace RoomTime.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Bookings")]
public class BookingsController : ControllerBase
{
    [HttpGet] public IActionResult GetAll() => Ok(new[] {  });
}
