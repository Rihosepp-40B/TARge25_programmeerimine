using TARge25_Shop.Core.Domain.Library;
using TARge25_Shop.Core.Dto.Library;

namespace TARge25_Shop.Core.ServiceInterface.ILibrary
{
    public interface IBookServices
    {
        Task<Book> Create(BookDto dto);
        Task<List<Book>> GetBooksBy(BookDto dto);
    }
}
