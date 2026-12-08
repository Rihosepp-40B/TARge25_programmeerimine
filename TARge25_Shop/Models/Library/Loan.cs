namespace TARge25_Shop.Models.Library
{
    public class Loan
    {
        public Guid Id { get; set; }

        // Võõrvõtmed
        public string BookId { get; set; }
        public string ReaderId { get; set; }

        // Laenutusega seotud kuupäevad
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // Navigatsiooni omadused
        public Book Book { get; set; }
        public Reader Reader { get; set; }
    }
}
