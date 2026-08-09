using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HackerRank1.Api.Common;
using HackerRank1.Api.Features.Books;
using HackerRank1.Api.Features.Books.Create;
using HackerRank1.Api.Features.Books.GetByLibrary;

namespace HackerRank1.Api.Controllers
{
    [ApiController]
    [Route("api/libraries/{libraryId}/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly GetBooksByLibraryHandler _getBooksByLibrary;
        private readonly CreateBookHandler _createBook;

        public BooksController(GetBooksByLibraryHandler getBooksByLibrary, CreateBookHandler createBook)
        {
            _getBooksByLibrary = getBooksByLibrary;
            _createBook = createBook;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int libraryId)
        {
            var result = await _getBooksByLibrary.HandleAsync(libraryId, null);
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int libraryId, BookRequest request)
        {
            var result = await _createBook.HandleAsync(libraryId, request);
            if (result.Status == ServiceResultStatus.NotFound)
                return NotFound();

            return Created($"/api/libraries/{libraryId}/books/{result.Value!.Id}", result.Value);
        }
    }
}
