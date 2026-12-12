using System.ComponentModel.DataAnnotations;

namespace TARge25_Shop.Models.Library
{
    public class ReaderCreateViewModel
    {
        public string FullName { get; set; }
        
        [EmailAddress]
        public string Email { get; set; }
    }
}
