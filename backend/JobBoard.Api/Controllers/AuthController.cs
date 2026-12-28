using JobBoard.Api.Authorization;
using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController, Route("api/v1/auth"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthController(IAuthenticationService accounts) : ControllerBase
{
    [HttpPost("register"), ProducesResponseType<Account>(201)]
    public async Task<ActionResult<Account>> Register(RegisterInput input) =>
        StatusCode(201, await accounts.RegisterAsync(input));

    [HttpPost("login")]
    public Task<SessionToken> Login(LoginInput input) => accounts.LoginAsync(input);

    [Authorize, HttpGet("me")]
    public Account Me() => HttpContext.Current();

    [Authorize, HttpPost("logout"), ProducesResponseType(204)]
    public async Task<IActionResult> Logout()
    {
        await accounts.LogoutAsync(HttpContext.Current(), HttpContext.SessionNumber());
        return NoContent();
    }
}
