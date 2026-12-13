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
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == dto.BookId);
            var reader = await _context.Readers.FirstOrDefaultAsync(r => r.Id == dto.ReaderId);

            if(book == null || reader == null || !book.IsAvailable)
            {
                return null;
            }

            Loan loan = new Loan();

            loan.Id = Guid.NewGuid();
            loan.BookId = dto.BookId;
            loan.ReaderId = dto.ReaderId;
            loan.LoanDate = DateTime.Now;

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
                .Include(l => l.Book)
                .Include(l => l.Reader)
                .FirstOrDefaultAsync(x => x.Id == id);

            return loan;
        }

        public async Task<List<LoanDto>> GetLoansAsync(string title, Guid? readerId, bool? isReturned)
        {
            var query = _context.Loans
                .OrderByDescending(book => book.LoanDate)
                    //.ThenByDescending(book => book.ReturnDate)
                .Include(loan => loan.Book)
                .Include(loan => loan.Reader)
                .AsQueryable();

            if (isReturned.HasValue)
            {
                if (isReturned.Value == true)
                    query = query.Where(loan => loan.ReturnDate != null);
                else
                    query = query.Where(loan => loan.ReturnDate == null);
            }

            if (readerId.HasValue && readerId.Value != Guid.Empty)
                query = query.Where(loan => loan.ReaderId == readerId.Value);

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(loan => loan.Book.Title.Contains(title));

            var result = await query
                .Select(loan => new LoanDto
                {
                    Id = loan.Id,
                    BookId = loan.BookId,
                    ReaderId = loan.ReaderId,
                    LoanDate = loan.LoanDate,
                    ReturnDate = loan.ReturnDate,

                    BookTitle = loan.Book.Title,
                    ReaderName = loan.Reader.FullName
                })
                .ToListAsync();

            return result;
        }

        public async Task<Loan> ReturnLoanAsync(LoanDto dto)
        {
            var loan = await DetailAsync(dto.Id);

            if (loan == null)
                return null;

            loan.ReturnDate = dto.ReturnDate ?? DateTime.Now;

            if (loan.Book != null)
                loan.Book.IsAvailable = true;

            loan.Book.IsAvailable = true;

            await _context.SaveChangesAsync();

            return loan;
        }
    }
}
