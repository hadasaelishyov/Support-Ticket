using Backend.Models;
using System.Net.Mail;
using System.Net;

namespace Backend.Services
{
    public class GmailEmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<GmailEmailService> _logger;

        public GmailEmailService(
            IConfiguration configuration,
            ILogger<GmailEmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public Task SendTicketCreatedEmailAsync(Ticket ticket)
        {
            var trackingUrl = GetTicketTrackingUrl(ticket.Id);

            var subject = "Your support ticket was created";

            var body = $"""
        Hello {ticket.FullName},

        Your support ticket was created successfully.

        Ticket ID:
        {ticket.Id}

        You can track your ticket here:
        {trackingUrl}

        Current status:
        {ticket.Status}

        Thank you,
        Ticket Support Team
        """;

            return SendEmailAsync(ticket.Email, subject, body);
        }

        public Task SendTicketStatusChangedEmailAsync(Ticket ticket)
        {
            var trackingUrl = GetTicketTrackingUrl(ticket.Id);

            var subject = "Your support ticket status was updated";

            var body = $"""
        Hello {ticket.FullName},

        The status of your support ticket was updated.

        Ticket ID:
        {ticket.Id}

        New status:
        {ticket.Status}

        You can track your ticket here:
        {trackingUrl}

        Thank you,
        Ticket Support Team
        """;

            return SendEmailAsync(ticket.Email, subject, body);
        }

        public Task SendTicketResolutionUpdatedEmailAsync(Ticket ticket)
        {
            var trackingUrl = GetTicketTrackingUrl(ticket.Id);

            var subject = "Your support ticket resolution was updated";

            var body = $"""
        Hello {ticket.FullName},

        The resolution text for your support ticket was updated.

        Ticket ID:
        {ticket.Id}

        Resolution:
        {ticket.ResolutionText}

        You can track your ticket here:
        {trackingUrl}

        Thank you,
        Ticket Support Team
        """;

            return SendEmailAsync(ticket.Email, subject, body);
        }

        private async Task SendEmailAsync(string to, string subject, string body)
        {
            var smtpHost = _configuration["EmailSettings:SmtpHost"];
            var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
            var senderEmail = _configuration["EmailSettings:SenderEmail"];
            var senderName = _configuration["EmailSettings:SenderName"];
            var password = _configuration["EmailSettings:Password"];

            if (string.IsNullOrWhiteSpace(smtpHost) ||
                string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("Email settings are missing. Email was not sent.");
                return;
            }

            using var message = new MailMessage
            {
                From = new MailAddress(senderEmail, senderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };

            message.To.Add(to);

            using var smtpClient = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(senderEmail, password),
                EnableSsl = true
            };

            await smtpClient.SendMailAsync(message);
        }

        private string GetTicketTrackingUrl(Guid ticketId)
        {
            var clientBaseUrl = _configuration["EmailSettings:ClientBaseUrl"] ?? "http://localhost:4200";

            return $"{clientBaseUrl}/tickets/{ticketId}";
        }
    }
}
