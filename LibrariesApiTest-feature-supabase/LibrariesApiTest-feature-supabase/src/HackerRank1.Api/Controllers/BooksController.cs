using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HackerRank1.BusinessLogic.Services;
using HackerRank1.Entities.DTO;
using HackerRank1.Entities.Models;

namespace HackerRank1.Api.Controllers
{
    [ApiController]
    [Route("api/libraries/{libraryId}/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBooksService _booksService;

        public BooksController(IBooksService booksService)
        {
            _booksService = booksService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int libraryId)
        {
            var result = await _booksService.Get(libraryId, null);
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();

            return Ok(result.Value!.Select(ToForm));
        }

        [HttpPost]
        public async Task<IActionResult> Add(int libraryId, BookForm form)
        {
            var result = await _booksService.Add(libraryId, ToModel(form, libraryId));
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();
            if (result.Status == ServiceResultStatus.ValidationFailed)
                return BadRequest(result.Error);

            return Created($"/api/libraries/{libraryId}/books/{result.Value!.Id}", ToForm(result.Value!));
        }

        private static Book ToModel(BookForm form, int libraryId)
        {
            return new Book
            {
                Id = form.Id,
                Name = form.Name,
                Category = form.Category ?? string.Empty,
                LibraryId = libraryId
            };
        }

        private static BookForm ToForm(Book book)
        {
            return new BookForm
            {
                Id = book.Id,
                Name = book.Name,
                Category = book.Category,
                LibraryId = book.LibraryId
            };
        }
    }
}
