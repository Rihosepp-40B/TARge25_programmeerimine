using System.ComponentModel.DataAnnotations;

namespace TARge25_Shop.Models.Library
{
    public class Reader
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        // Navigatsiooniomadused
        public ICollection<Loan> Loans { get; set; }

        // Reader seos teiste klassidega
        // Üks lugeja võib olla seotud mitme laenutusega (Loans)
    }
}
