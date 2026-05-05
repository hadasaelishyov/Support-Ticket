namespace Backend.DTOs
{
    public class CreateTicketDto
    {
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }

    }
}
