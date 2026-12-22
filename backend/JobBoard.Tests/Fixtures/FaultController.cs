using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace JobBoard.Tests.Fixtures;

[ApiController, Route("__fixture")]
public class FaultController : ControllerBase
{
    [HttpGet("error")]
    public IActionResult ErrorCase() => throw new InvalidOperationException("INTERNAL_DIAGNOSTIC");

    [HttpGet("validate")]
    public IActionResult Input([FromQuery] int count) => Ok(count);

    [HttpGet("limit"), EnableRateLimiting("fixture")]
    public IActionResult Throttle() => Ok();
}
