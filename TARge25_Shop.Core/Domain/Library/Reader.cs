namespace TARge25_Shop.Core.Domain.Library
{
    public class Reader
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        // Navigatsiooniomadused
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        // Reader seos teiste klassidega
        // Üks lugeja võib olla seotud mitme laenutusega (Loans)
    }
}
