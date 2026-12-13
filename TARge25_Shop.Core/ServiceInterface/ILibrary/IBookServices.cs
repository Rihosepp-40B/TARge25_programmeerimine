using TARge25_Shop.Core.Domain.Library;
using TARge25_Shop.Core.Dto.Library;

namespace TARge25_Shop.Core.ServiceInterface.ILibrary
{
    public interface IBookServices
    {
        Task<Book> Create(BookDto dto);
        Task<Book> Update(BookDto dto);
        Task<Book> DetailAsync(Guid id);
        Task<Book> Delete(Guid id);
        Task<List<BookDto>> GetBooksAsync(BookDto dto);
        Task<List<BookDto>> SearchAsync(string query);
    }
}
