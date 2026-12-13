using TARge25_Shop.Core.Domain.Library;

namespace TARge25_Shop.Models.Library
{
    public class LoanCreateViewModel
    {
        public Guid BookId { get; set; }
        public Guid ReaderId { get; set; }

        // Laenutusega seotud kuupäevad
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // Navigatsiooniomadused 
        public Book Book { get; set; }
        public Reader Reader { get; set; }
    }
}
