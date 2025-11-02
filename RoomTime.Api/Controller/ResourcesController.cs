using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;

namespace RoomTime.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Resources")]
public class ResourcesController : ControllerBase
{
	[HttpGet] public IActionResult GetAll() => Ok(new[] {});
}
