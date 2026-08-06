using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace HackerRank1.Entities.DTO
{
    public class LibraryForm
    {
        [JsonPropertyName("id")]
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("location")]
        [JsonProperty("location")]
        public string Location { get; set; } = string.Empty;
    }
}
