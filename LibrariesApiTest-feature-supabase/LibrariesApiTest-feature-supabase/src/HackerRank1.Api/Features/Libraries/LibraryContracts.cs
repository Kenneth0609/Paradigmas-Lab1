using System.Text.Json.Serialization;
using HackerRank1.Api.Domain;

namespace HackerRank1.Api.Features.Libraries;

public class LibraryRequest
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;
}

public class LibraryResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;
}

internal static class LibraryMapper
{
    public static Library ToModel(LibraryRequest request)
    {
        return new Library
        {
            Id = request.Id,
            Name = request.Name,
            Location = request.Location
        };
    }

    public static LibraryResponse ToResponse(Library library)
    {
        return new LibraryResponse
        {
            Id = library.Id,
            Name = library.Name,
            Location = library.Location
        };
    }
}
