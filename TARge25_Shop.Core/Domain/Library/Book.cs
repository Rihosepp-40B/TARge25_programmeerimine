namespace TARge25_Shop.Core.Domain.Library
{
    public class Book
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; }

        // Navigatsiooniomadused
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        // Book seos teiste klassidega
        // Üks raamat võib olla seotud mitme laenutusega (Loans)
    }
}
