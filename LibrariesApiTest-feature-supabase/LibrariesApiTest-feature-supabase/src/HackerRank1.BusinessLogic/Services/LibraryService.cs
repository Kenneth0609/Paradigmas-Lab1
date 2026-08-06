using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HackerRank1.DataAccess.Data;
using HackerRank1.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.BusinessLogic.Services
{
    public class LibrariesService : ILibrariesService
    {
        private readonly LibraryContext _libraryContext;

        public LibrariesService(LibraryContext libraryContext)
        {
            _libraryContext = libraryContext;
        }

        public async Task<IEnumerable<Library>> GetAll()
        {
            return await _libraryContext.Libraries.ToListAsync();
        }

        public async Task<ServiceResult<Library>> GetById(int id)
        {
            var library = await _libraryContext.Libraries.SingleOrDefaultAsync(x => x.Id == id);

            return library == null
                ? ServiceResult<Library>.NotFound($"Library {id} was not found.")
                : ServiceResult<Library>.Success(library);
        }

        public async Task<ServiceResult<Library>> Add(Library library)
        {
            await _libraryContext.Libraries.AddAsync(library);

            await _libraryContext.SaveChangesAsync();
            return ServiceResult<Library>.Success(library);
        }

        public async Task<IEnumerable<Library>> AddRange(IEnumerable<Library> projects)
        {
            await _libraryContext.Libraries.AddRangeAsync(projects);
            await _libraryContext.SaveChangesAsync();
            return projects;
        }

        public async Task<ServiceResult<Library>> Update(int id, Library library)
        {
            var libraryForChanges = await _libraryContext.Libraries.SingleOrDefaultAsync(x => x.Id == id);
            if (libraryForChanges == null)
                return ServiceResult<Library>.NotFound($"Library {id} was not found.");

            libraryForChanges.Name = library.Name;
            libraryForChanges.Location = library.Location;

            _libraryContext.Libraries.Update(libraryForChanges);
            await _libraryContext.SaveChangesAsync();
            return ServiceResult<Library>.Success(libraryForChanges);
        }

        public async Task<ServiceResult> Delete(int id)
        {
            var library = await _libraryContext.Libraries.SingleOrDefaultAsync(x => x.Id == id);
            if (library == null)
                return ServiceResult.NotFound($"Library {id} was not found.");

            _libraryContext.Libraries.Remove(library);
            await _libraryContext.SaveChangesAsync();
            return ServiceResult.Success();
        }
    }

    public interface ILibrariesService
    {
        Task<IEnumerable<Library>> GetAll();

        Task<ServiceResult<Library>> GetById(int id);

        Task<ServiceResult<Library>> Add(Library library);

        Task<ServiceResult<Library>> Update(int id, Library library);

        Task<ServiceResult> Delete(int id);
    }
}
