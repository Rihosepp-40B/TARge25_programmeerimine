namespace TARge25_Shop.Core.Domain.Library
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

        // Navigatsiooniomadused 
        public Book Book { get; set; }
        public Reader Reader { get; set; }

        // Loan seos teiste klassidega
        // Üks laenutus on seotud ühe raamatu (Book) ja ühe lugejaga (Reader)
    }
}
