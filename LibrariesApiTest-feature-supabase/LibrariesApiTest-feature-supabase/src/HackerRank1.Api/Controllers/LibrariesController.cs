using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HackerRank1.Api.Common;
using HackerRank1.Api.Features.Libraries;
using HackerRank1.Api.Features.Libraries.Create;
using HackerRank1.Api.Features.Libraries.Delete;
using HackerRank1.Api.Features.Libraries.GetAll;
using HackerRank1.Api.Features.Libraries.GetById;
using HackerRank1.Api.Features.Libraries.Update;

namespace HackerRank1.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrariesController : ControllerBase
    {
        private readonly GetAllLibrariesHandler _getAllLibraries;
        private readonly GetLibraryByIdHandler _getLibraryById;
        private readonly CreateLibraryHandler _createLibrary;
        private readonly UpdateLibraryHandler _updateLibrary;
        private readonly DeleteLibraryHandler _deleteLibrary;

        public LibrariesController(
            GetAllLibrariesHandler getAllLibraries,
            GetLibraryByIdHandler getLibraryById,
            CreateLibraryHandler createLibrary,
            UpdateLibraryHandler updateLibrary,
            DeleteLibraryHandler deleteLibrary)
        {
            _getAllLibraries = getAllLibraries;
            _getLibraryById = getLibraryById;
            _createLibrary = createLibrary;
            _updateLibrary = updateLibrary;
            _deleteLibrary = deleteLibrary;
        }

        [HttpGet]        
        public async Task<IActionResult> GetAll()
        {
            var libraries = await _getAllLibraries.HandleAsync();
            return Ok(libraries);
        }

        [HttpGet("{libraryId}")]
        public async Task<IActionResult> Get(int libraryId)
        {
            var result = await _getLibraryById.HandleAsync(libraryId);
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();

            return Ok(result.Value);
        }

        [HttpPost]        
        public async Task<IActionResult> Add(LibraryRequest request)
        {
            var result = await _createLibrary.HandleAsync(request);
            return Ok(result.Value);
        }

        [HttpPut("{libraryId}")]
        public async Task<IActionResult> Update(int libraryId, LibraryRequest request)
        {
            var result = await _updateLibrary.HandleAsync(libraryId, request);
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{libraryId}")]
        public async Task<IActionResult> Delete(int libraryId)
        {
            var result = await _deleteLibrary.HandleAsync(libraryId);
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();

            return NoContent();
        }
    }
}
