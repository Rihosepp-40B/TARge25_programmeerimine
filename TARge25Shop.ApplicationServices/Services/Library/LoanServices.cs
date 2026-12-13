using Microsoft.EntityFrameworkCore;
using TARge25_Shop.Core.Domain.Library;
using TARge25_Shop.Core.Dto.Library;
using TARge25_Shop.Core.ServiceInterface.ILibrary;
using TARge25_Shop.Data;

namespace TARge25_Shop.ApplicationServices.Services.Library
{
    public class LoanServices : ILoanServices
    {
        private readonly TARge25_ShopContext _context;

        public LoanServices(TARge25_ShopContext context)
        {
            _context = context;
        }

        public async Task<Loan> Create(LoanDto dto)
        {
            Loan loan = new Loan();

            loan.Id = Guid.NewGuid();
            loan.BookId = dto.BookId;
            loan.ReaderId = dto.ReaderId;
            loan.LoanDate = DateTime.Now;

            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == dto.BookId);

            var reader = await _context.Readers.FirstOrDefaultAsync(r => r.Id == dto.ReaderId);

            if(book == null || reader == null)
            {
                return null;
            }

            book.IsAvailable = false;

            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();

            return loan;
        }

        public async Task<Loan> Update(LoanDto dto)
        {
            Loan loan = new();

            loan.Id = dto.Id;
            loan.BookId = dto.BookId;
            loan.ReaderId = dto.ReaderId;
            loan.LoanDate = dto.LoanDate;
            loan.ReturnDate = dto.ReturnDate;

            _context.Loans.Update(loan);
            await _context.SaveChangesAsync();

            return loan;
        }

        public async Task<Loan> DetailAsync(Guid id)
        {
            var loan = await _context.Loans
                .FirstOrDefaultAsync(x => x.Id == id);

            return loan;
        }
    }
}
