using TARge25_Shop.Core.Domain.Library;

namespace TARge25_Shop.Models.Library
{
    public class LoansViewModel
    {
        public Guid Id { get; set; }

        // Võõrvõtmed
        public Guid BookId { get; set; }
        public Guid ReaderId { get; set; }

        //Kuvatavad andmed
        public string Title { get; set; }
        public string Reader { get; set; }

        // Laenutusega seotud kuupäevad
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
