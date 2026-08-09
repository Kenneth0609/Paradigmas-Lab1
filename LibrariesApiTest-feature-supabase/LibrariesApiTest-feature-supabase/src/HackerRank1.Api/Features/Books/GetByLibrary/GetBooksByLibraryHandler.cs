using HackerRank1.Api.Common;
using HackerRank1.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Api.Features.Books.GetByLibrary;

public class GetBooksByLibraryHandler
{
    private readonly LibraryContext _context;

    public GetBooksByLibraryHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<IReadOnlyList<BookResponse>>> HandleAsync(int libraryId, int[]? ids = null)
    {
        if (!await _context.Libraries.AnyAsync(l => l.Id == libraryId))
            return ServiceResult<IReadOnlyList<BookResponse>>.NotFound($"Library {libraryId} was not found.");

        var query = _context.Books.AsQueryable().Where(b => b.LibraryId == libraryId);
        if (ids != null && ids.Any())
            query = query.Where(b => ids.Contains(b.Id));

        var books = await query.ToListAsync();
        return ServiceResult<IReadOnlyList<BookResponse>>.Success(books.Select(BookMapper.ToResponse).ToList());
    }
}
