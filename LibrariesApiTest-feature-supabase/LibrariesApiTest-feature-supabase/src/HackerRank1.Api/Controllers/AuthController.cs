using HackerRank1.Api.Common;
using HackerRank1.Api.Features.Authentication.Login;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Api.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly LoginHandler _login;

    public AuthController(LoginHandler login)
    {
        _login = login;
    }

    [HttpPost("/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request) 
    {
        var result = await _login.HandleAsync(request);
        if (result.Status == ServiceResultStatus.Unauthorized)
            return Unauthorized();

        return Ok(result.Value);
    }
}
