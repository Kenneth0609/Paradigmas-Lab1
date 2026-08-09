using System.Text.Json.Serialization;
using HackerRank1.Api.Domain;

namespace HackerRank1.Api.Features.Books;

public class BookRequest
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("libraryId")]
    public int LibraryId { get; set; }
}

public class BookResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("libraryId")]
    public int LibraryId { get; set; }
}

internal static class BookMapper
{
    public static BookResponse ToResponse(Book book)
    {
        return new BookResponse
        {
            Id = book.Id,
            Name = book.Name,
            Category = book.Category,
            LibraryId = book.LibraryId
        };
    }
}
