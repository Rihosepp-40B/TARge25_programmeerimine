using TARge25_Shop.Core.Domain.Library;
using TARge25_Shop.Core.Dto.Library;

namespace TARge25_Shop.Core.ServiceInterface.ILibrary
{
    public interface IReaderServices
    {
        Task<Reader> Create(ReaderDto dto);
    }
}
