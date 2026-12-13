namespace TARge25_Shop.Core.Dto.Library
{
    public class BookDto
    {
        public Guid id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublishedYear { get; set; }
        public bool? IsAvailable { get; set; }
    }
}
