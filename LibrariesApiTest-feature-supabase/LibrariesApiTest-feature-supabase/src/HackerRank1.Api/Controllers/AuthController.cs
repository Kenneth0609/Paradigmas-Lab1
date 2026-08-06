using HackerRank1.BusinessLogic.Services;
using HackerRank1.Entities.DTO;
using HackerRank1.Entities.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HackerRank1.BusinessLogic.Helpers;

namespace HackerRank1.Api.Controllers;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService authenticationService;
    
    private readonly JwtSettings jwtSettings;

    public AuthController(IAuthenticationService _authenticationService, JwtSettings _jwtSettings)
    {
        authenticationService = _authenticationService;
        jwtSettings = _jwtSettings;
    }

    [HttpPost("/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(User user) 
    {
        var result = await authenticationService.AuthenticateAsync(user.Email, user.Password);
        if (result.Status == ServiceResultStatus.Unauthorized || result.Value == null)
            return Unauthorized();

        var token = TokenGenerator.GenerateToken(result.Value, jwtSettings);

        return Ok(new TokenResponse(token));
    }
}
