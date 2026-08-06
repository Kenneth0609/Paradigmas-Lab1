using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace HackerRank1.Entities.DTO;

public class TokenResponse
{
    public TokenResponse(string token)
    {
        Token = token;
    }

    [JsonPropertyName("token")]
    [JsonProperty("token")]
    public string Token { get; }
}
