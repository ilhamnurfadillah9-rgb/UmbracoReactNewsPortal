namespace CompanyNewsPortal.Models
{
    public class NewsItemDto
    {
        public int Id { get; set; } // Tambahkan ini untuk memenuhi Requirement 3
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public bool IsFeature { get; set; }
    }
}