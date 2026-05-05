namespace Backend.Models
{
    public class TicketImage
    {
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string RelativePath { get; set; } = string.Empty;
    }
}
