using HackerRank1.Api.Common;
using HackerRank1.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Api.Features.Libraries.Delete;

public class DeleteLibraryHandler
{
    private readonly LibraryContext _context;

    public DeleteLibraryHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult> HandleAsync(int id)
    {
        var library = await _context.Libraries.SingleOrDefaultAsync(l => l.Id == id);
        if (library == null)
            return ServiceResult.NotFound($"Library {id} was not found.");

        _context.Libraries.Remove(library);
        await _context.SaveChangesAsync();
        return ServiceResult.Success();
    }
}
