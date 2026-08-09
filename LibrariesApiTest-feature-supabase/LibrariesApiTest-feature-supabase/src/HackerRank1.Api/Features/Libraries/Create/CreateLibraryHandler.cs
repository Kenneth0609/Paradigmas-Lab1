using HackerRank1.Api.Common;
using HackerRank1.Api.Data;

namespace HackerRank1.Api.Features.Libraries.Create;

public class CreateLibraryHandler
{
    private readonly LibraryContext _context;

    public CreateLibraryHandler(LibraryContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<LibraryResponse>> HandleAsync(LibraryRequest request)
    {
        var library = LibraryMapper.ToModel(request);
        await _context.Libraries.AddAsync(library);
        await _context.SaveChangesAsync();

        return ServiceResult<LibraryResponse>.Success(LibraryMapper.ToResponse(library));
    }
}
