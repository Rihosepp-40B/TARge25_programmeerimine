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

        public async Task<List<Book>> GetBooksBy(BookDto dto)
        {
            IQueryable<Book> query = _context.Books;

            if (!string.IsNullOrEmpty(dto.Title))
            {
                query = query.Where(book => book.Title == dto.Title);
            }

            if (!string.IsNullOrEmpty(dto.Author))
            {
                query = query.Where(book => book.Author == dto.Author);
            }

            if (dto.PublishedYear > 0)
            {
                query = query.Where(book => book.PublishedYear == dto.PublishedYear);
            }

            if (dto.IsAvailable.HasValue)
            {
                query = query.Where(book => book.IsAvailable == dto.IsAvailable.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<Book> Update(BookDto dto)
        {
            Book book = new();

            book.Id = dto.id;
            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishedYear = dto.PublishedYear;
            book.IsAvailable = (bool)dto.IsAvailable;

            _context.Books.Update(book);
            await _context.SaveChangesAsync();

            return book;
        }
    }
}
