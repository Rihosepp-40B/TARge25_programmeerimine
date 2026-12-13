using TARge25_Shop.Core.Domain.Library;
using TARge25_Shop.Core.Dto.Library;
using TARge25_Shop.Core.ServiceInterface.ILibrary;
using TARge25_Shop.Data;
using Microsoft.EntityFrameworkCore;

namespace TARge25_Shop.ApplicationServices.Services.Library
{
    public class ReaderServices : IReaderServices
    {
        private readonly TARge25_ShopContext _context;

        public ReaderServices(TARge25_ShopContext context)
        {
            _context = context;
        }

        public async Task<Reader> Create(ReaderDto dto)
        {
            Reader reader = new Reader();

            reader.Id = Guid.NewGuid();
            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            await _context.Readers.AddAsync(reader);
            await _context.SaveChangesAsync();

            return reader;
        }

        public async Task<List<ReaderDto>> SearchAsync(string query)
        {
            var readers = await _context.Readers
                .Where(reader => reader.FullName.Contains(query))
                .Take(10)
                .Select(reader => new ReaderDto
                {
                    Id = reader.Id,
                    FullName = reader.FullName,
                    Email = reader.Email
                }).ToListAsync();

            return readers;
        }
    }
}
