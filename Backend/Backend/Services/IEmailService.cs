using Backend.Models;

namespace Backend.Services
{
    public interface IEmailService
    {
        Task SendTicketCreatedEmailAsync(Ticket ticket);

        Task SendTicketStatusChangedEmailAsync(Ticket ticket);

        Task SendTicketResolutionUpdatedEmailAsync(Ticket ticket);
    }
}
