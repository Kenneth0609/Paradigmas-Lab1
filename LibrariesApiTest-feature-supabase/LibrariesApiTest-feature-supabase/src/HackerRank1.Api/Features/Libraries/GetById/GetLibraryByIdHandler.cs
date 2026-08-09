using HackerRank1.Api.Common;
using HackerRank1.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Api.Features.Libraries.GetById;

public class GetLibraryByIdHandler
{
    private readonly LibraryContext _context;

    public GetLibraryByIdHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<LibraryResponse>> HandleAsync(int id)
    {
        var library = await _context.Libraries.SingleOrDefaultAsync(l => l.Id == id);
        return library == null
            ? ServiceResult<LibraryResponse>.NotFound($"Library {id} was not found.")
            : ServiceResult<LibraryResponse>.Success(LibraryMapper.ToResponse(library));
    }
}
