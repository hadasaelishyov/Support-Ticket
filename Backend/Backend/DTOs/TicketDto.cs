using Backend.Models;

namespace Backend.DTOs
{
    public class TicketDto
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? AiSummary { get; set; }

        public string? ImageUrl { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? ResolutionText { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public static TicketDto FromModel(Ticket ticket)
        {
            return new TicketDto
            {
                Id = ticket.Id,
                FullName = ticket.FullName,
                Email = ticket.Email,
                Description = ticket.Description,
                AiSummary = ticket.AiSummary,
                ImageUrl = ticket.Image?.RelativePath,
                Status = ticket.Status.ToString(),
                ResolutionText = ticket.ResolutionText,
                CreatedAt = ticket.CreatedAt,
                UpdatedAt = ticket.UpdatedAt
            };
        }
    }
}
