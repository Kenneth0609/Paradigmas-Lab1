using HackerRank1.DataAccess.Data;
using HackerRank1.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.BusinessLogic.Services
{
    public class BooksService : IBooksService
    {
        private readonly LibraryContext _libraryContext;

        public BooksService(LibraryContext libraryContext)
        {
            _libraryContext = libraryContext;
        }

        public async Task<ServiceResult<IEnumerable<Book>>> Get(int libraryId, int[]? ids)
        {
            if (!await LibraryExists(libraryId))
                return ServiceResult<IEnumerable<Book>>.NotFound($"Library {libraryId} was not found.");

            var query = _libraryContext.Books.AsQueryable().Where(b => b.LibraryId == libraryId);

            if (ids != null && ids.Any())
                query = query.Where(b => ids.Contains(b.Id));

            return ServiceResult<IEnumerable<Book>>.Success(await query.ToListAsync());
        }

        public async Task<ServiceResult<Book>> Add(int libraryId, Book book)
        {
            if (!await LibraryExists(libraryId))
                return ServiceResult<Book>.NotFound($"Library {libraryId} was not found.");

            book.LibraryId = libraryId;
            book.Category ??= string.Empty;

            await _libraryContext.Books.AddAsync(book);
            await _libraryContext.SaveChangesAsync();
            return ServiceResult<Book>.Success(book);
        }

        public async Task<ServiceResult<Book>> Update(int libraryId, int bookId, Book book)
        {
            if (!await LibraryExists(libraryId))
                return ServiceResult<Book>.NotFound($"Library {libraryId} was not found.");

            var bookForChanges = await _libraryContext.Books
                .SingleOrDefaultAsync(b => b.LibraryId == libraryId && b.Id == bookId);
            if (bookForChanges == null)
                return ServiceResult<Book>.NotFound($"Book {bookId} was not found.");

            bookForChanges.Name = book.Name;
            bookForChanges.Category = book.Category ?? string.Empty;

            _libraryContext.Books.Update(bookForChanges);
            await _libraryContext.SaveChangesAsync();
            return ServiceResult<Book>.Success(bookForChanges);
        }

        public async Task<ServiceResult> Delete(int libraryId, int bookId)
        {
            if (!await LibraryExists(libraryId))
                return ServiceResult.NotFound($"Library {libraryId} was not found.");

            var book = await _libraryContext.Books
                .SingleOrDefaultAsync(b => b.LibraryId == libraryId && b.Id == bookId);
            if (book == null)
                return ServiceResult.NotFound($"Book {bookId} was not found.");

            _libraryContext.Books.Remove(book);
            await _libraryContext.SaveChangesAsync();
            return ServiceResult.Success();
        }

        private Task<bool> LibraryExists(int libraryId)
        {
            return _libraryContext.Libraries.AnyAsync(l => l.Id == libraryId);
        }
    }

    public interface IBooksService
    {
        Task<ServiceResult<IEnumerable<Book>>> Get(int libraryId, int[]? ids);

        Task<ServiceResult<Book>> Add(int libraryId, Book book);

        Task<ServiceResult<Book>> Update(int libraryId, int bookId, Book book);

        Task<ServiceResult> Delete(int libraryId, int bookId);
    }
}
