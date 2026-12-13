
using TARge25_Shop.Core.Domain.Library;
using TARge25_Shop.Core.Dto.Library;

namespace TARge25_Shop.Core.ServiceInterface.ILibrary
{
    public interface ILoanServices
    {
        Task<Loan> Create(LoanDto dto);
        Task<Loan> Update(LoanDto dto);
        Task<Loan> DetailAsync(Guid id);
        Task<List<LoanDto>> GetLoansAsync(string title, Guid? readerId, bool? isReturned);
        Task<Loan> ReturnLoanAsync(LoanDto dto);
    }
}
