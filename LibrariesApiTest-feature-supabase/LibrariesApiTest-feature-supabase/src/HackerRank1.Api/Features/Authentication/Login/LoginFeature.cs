using System.Text.Json.Serialization;
using HackerRank1.Api.Common;
using HackerRank1.Api.Security;

namespace HackerRank1.Api.Features.Authentication.Login;

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public LoginResponse(string token)
    {
        Token = token;
    }

    [JsonPropertyName("token")]
    public string Token { get; }
}

public class LoginHandler
{
    private readonly JwtTokenService _tokens;

    public LoginHandler(JwtTokenService tokens)
    {
        _tokens = tokens;
    }

    public Task<ServiceResult<LoginResponse>> HandleAsync(LoginRequest request)
    {
        if (request.Email == "admin" && request.Password == "1234")
        {
            return Task.FromResult(ServiceResult<LoginResponse>.Success(
                new LoginResponse(_tokens.GenerateToken(1, request.Email, "admin"))));
        }

        return Task.FromResult(ServiceResult<LoginResponse>.Unauthorized("Invalid credentials."));
    }
}
