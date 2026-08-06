using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace HackerRank1.Entities.DTO;

public class BookForm
{
    [JsonPropertyName("id")]
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    [JsonProperty("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("libraryId")]
    [JsonProperty("libraryId")]
    public int LibraryId { get; set; }
}
