using HackerRank1.Api.Common;
using HackerRank1.Api.Data;
using HackerRank1.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Api.Features.Books.Create;

public class CreateBookHandler
{
    private readonly LibraryContext _context;

    public CreateBookHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<BookResponse>> HandleAsync(int libraryId, BookRequest request)
    {
        if (!await _context.Libraries.AnyAsync(l => l.Id == libraryId))
            return ServiceResult<BookResponse>.NotFound($"Library {libraryId} was not found.");

        var book = new Book
        {
            Id = request.Id,
            Name = request.Name,
            Category = request.Category ?? string.Empty,
            LibraryId = libraryId
        };

        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();

        return ServiceResult<BookResponse>.Success(BookMapper.ToResponse(book));
    }
}
