using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HackerRank1.BusinessLogic.Services;
using HackerRank1.Entities.DTO;
using HackerRank1.Entities.Models;

namespace HackerRank1.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrariesController : ControllerBase
    {
        private readonly ILibrariesService _librariesService;

        public LibrariesController(ILibrariesService librariesService)
        {
            _librariesService = librariesService;
        }

        [HttpGet]        
        public async Task<IActionResult> GetAll()
        {
            var libraries = await _librariesService.GetAll();
            return Ok(libraries.Select(ToForm));
        }

        [HttpGet("{libraryId}")]
        public async Task<IActionResult> Get(int libraryId)
        {
            var result = await _librariesService.GetById(libraryId);
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();

            return Ok(ToForm(result.Value!));
        }

        [HttpPost]        
        public async Task<IActionResult> Add(LibraryForm form)
        {
            var result = await _librariesService.Add(ToModel(form));
            if (result.Status == ServiceResultStatus.ValidationFailed)
                return BadRequest(result.Error);

            return Ok(ToForm(result.Value!));
        }

        [HttpPut("{libraryId}")]
        public async Task<IActionResult> Update(int libraryId, LibraryForm form)
        {
            var result = await _librariesService.Update(libraryId, ToModel(form, libraryId));
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();
            if (result.Status == ServiceResultStatus.ValidationFailed)
                return BadRequest(result.Error);

            return NoContent();
        }

        [HttpDelete("{libraryId}")]
        public async Task<IActionResult> Delete(int libraryId)
        {
            var result = await _librariesService.Delete(libraryId);
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();

            return NoContent();
        }

        private static Library ToModel(LibraryForm form, int? id = null)
        {
            return new Library
            {
                Id = id ?? form.Id,
                Name = form.Name,
                Location = form.Location
            };
        }

        private static LibraryForm ToForm(Library library)
        {
            return new LibraryForm
            {
                Id = library.Id,
                Name = library.Name,
                Location = library.Location
            };
        }
    }
}
