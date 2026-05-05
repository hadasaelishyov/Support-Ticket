namespace Backend.Models
{
    public class Ticket
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? AiSummary { get; set; }

        public TicketImage? Image { get; set; }
            
        public TicketStatus Status { get; set; } = TicketStatus.Open;

        public string? ResolutionText { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
