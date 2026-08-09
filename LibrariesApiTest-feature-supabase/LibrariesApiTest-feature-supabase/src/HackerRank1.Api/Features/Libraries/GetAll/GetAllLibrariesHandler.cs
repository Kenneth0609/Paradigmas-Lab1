using HackerRank1.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Api.Features.Libraries.GetAll;

public class GetAllLibrariesHandler
{
    private readonly LibraryContext _context;

    public GetAllLibrariesHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LibraryResponse>> HandleAsync()
    {
        var libraries = await _context.Libraries.ToListAsync();
        return libraries.Select(LibraryMapper.ToResponse).ToList();
    }
}
