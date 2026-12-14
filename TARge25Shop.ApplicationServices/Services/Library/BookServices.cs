using Microsoft.EntityFrameworkCore;
using TARge25_Shop.Core.Domain.Library;
using TARge25_Shop.Core.Dto.Library;
using TARge25_Shop.Core.ServiceInterface.ILibrary;
using TARge25_Shop.Data;

namespace TARge25_Shop.ApplicationServices.Services.Library
{
    public class BookServices : IBookServices
    {
        private readonly TARge25_ShopContext _context;

        public BookServices(TARge25_ShopContext context)
        {
            _context = context;
        }

        public async Task<Book> Create(BookDto dto)
        {
            Book book = new Book();

            book.Id = Guid.NewGuid();
            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishedYear = dto.PublishedYear;
            book.IsAvailable = true;

            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book> Update(BookDto dto)
        {
            Book book = new();

            book.Id = dto.Id;
            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishedYear = dto.PublishedYear;
            book.IsAvailable = (bool)dto.IsAvailable;

            _context.Books.Update(book);
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book> DetailAsync(Guid id)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);

            return book;
        }
        
        public async Task<Book> Delete(Guid id)
        {
            var result = await DetailAsync(id);
            if (!result.IsAvailable)
            {
                return null;
            }
                _context.Books.Remove(result);
            
            await _context.SaveChangesAsync();

            return result;
                
        }

        public async Task<List<BookDto>> GetBooksAsync(BookDto dto)
        {
            IQueryable<Book> query = _context.Books;

            if (!string.IsNullOrEmpty(dto.Title))
                query = query.Where(book => book.Title.Contains(dto.Title));

            if (!string.IsNullOrEmpty(dto.Author))
                query = query.Where(book => book.Author.Contains(dto.Author));

            if (dto.PublishedYear > 0)
                query = query.Where(book => book.PublishedYear == dto.PublishedYear);

            if (dto.IsAvailable.HasValue)
                query = query.Where(book => book.IsAvailable == dto.IsAvailable.Value);

            var result = await query.Select(book => new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
            }).ToListAsync();

            return result;
        }

        public async Task<List<BookDto>> SearchAsync(string query)
        {
            var books = await _context.Books
                .Where(book => book.Title.Contains(query) || book.Author.Contains(query))
                .Where(book => book.IsAvailable.Equals(true))
                .Take(10)
                .Select(book => new BookDto
                { 
                    Id = book.Id,
                    Title = book.Title, 
                    PublishedYear = book.PublishedYear, 
                    Author = book.Author 
                })
                .ToListAsync();

            return books;
        }
    }
}
