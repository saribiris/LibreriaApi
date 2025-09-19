namespace OpenLibraryMvc.Models
{
    public class BookViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int? FirstPublishYear { get; set; }
        public int? CoverId { get; set; }

        public string CoverUrl => CoverId.HasValue ? $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg" : "/css/placeholder.png";
    }
}
