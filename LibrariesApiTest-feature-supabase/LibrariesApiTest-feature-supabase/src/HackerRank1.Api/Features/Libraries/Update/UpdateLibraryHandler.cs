using HackerRank1.Api.Common;
using HackerRank1.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Api.Features.Libraries.Update;

public class UpdateLibraryHandler
{
    private readonly LibraryContext _context;

    public UpdateLibraryHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<LibraryResponse>> HandleAsync(int id, LibraryRequest request)
    {
        var library = await _context.Libraries.SingleOrDefaultAsync(l => l.Id == id);
        if (library == null)
            return ServiceResult<LibraryResponse>.NotFound($"Library {id} was not found.");

        library.Name = request.Name;
        library.Location = request.Location;
        await _context.SaveChangesAsync();

        return ServiceResult<LibraryResponse>.Success(LibraryMapper.ToResponse(library));
    }
}
