using TARge25_Shop.Core.Domain.Library;

namespace TARge25_Shop.Models.Library
{
    public class LoanUpdateViewModel
    {
        public Guid Id { get; set; }
        public Guid BookId { get; set; }
        public Guid ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public string Title { get; set; }
        public string Reader { get; set; }
    }
}
