using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;

namespace RoomTime.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Users")]
public class UsersController : ControllerBase
{
	[HttpGet] public IActionResult GetAll() => Ok(new[] { });

	[HttpGet("internal")]                   
	[ApiExplorerSettings(IgnoreApi = true)]
	public IActionResult Internal() => Ok();
}
