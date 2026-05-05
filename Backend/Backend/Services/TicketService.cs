using Backend.DTOs;
using Backend.Models;
using Backend.Repositories;

namespace Backend.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IEmailService _emailService;


        public TicketService(
            ITicketRepository ticketRepository,
            IFileStorageService fileStorageService,
            IEmailService emailService)
        {
            _ticketRepository = ticketRepository;
            _fileStorageService = fileStorageService;
            _emailService = emailService;
        }

        public async Task<TicketDto> CreateTicketAsync(CreateTicketDto dto)
        {
            ValidateCreateTicket(dto);

            var image = await _fileStorageService.SaveImageAsync(dto.Image);

            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim(),
                Description = dto.Description.Trim(),
                Image = image,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _ticketRepository.AddAsync(ticket);
            try
            {
                await _emailService.SendTicketCreatedEmailAsync(ticket);
            }
            catch
            {
                // For now, ticket creation should not fail if email sending fails.
            }

            return TicketDto.FromModel(ticket);
        }

        public async Task<TicketDto?> GetTicketByIdAsync(Guid id)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);

            if (ticket == null)
                return null;

            return TicketDto.FromModel(ticket);
        }

        public async Task<List<TicketDto>> GetAllTicketsAsync(
            TicketStatus? status,
            string? searchText)
        {
            var tickets = await _ticketRepository.GetAllAsync();

            if (status.HasValue)
            {
                tickets = tickets
                    .Where(ticket => ticket.Status == status.Value)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var normalizedSearchText = searchText.Trim().ToLower();

                tickets = tickets
                    .Where(ticket =>
                        ticket.FullName.ToLower().Contains(normalizedSearchText) ||
                        ticket.Description.ToLower().Contains(normalizedSearchText))
                    .ToList();
            }

            return tickets
                .OrderByDescending(ticket => ticket.CreatedAt)
                .Select(TicketDto.FromModel)
                .ToList();
        }

        public async Task<TicketDto?> UpdateTicketStatusAsync(
            Guid id,
            UpdateTicketStatusDto dto)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);

            if (ticket == null)
                return null;

            ticket.Status = dto.Status;
            ticket.UpdatedAt = DateTime.Now;

            await _ticketRepository.UpdateAsync(ticket);
            try
            {
                await _emailService.SendTicketStatusChangedEmailAsync(ticket);
            }
            catch
            {
                // For now, ticket creation should not fail if email sending fails.
            }
            return TicketDto.FromModel(ticket);
        }

        public async Task<TicketDto?> UpdateTicketResolutionAsync(
            Guid id,
            UpdateTicketResolutionDto dto)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);

            if (ticket == null)
                return null;

            ticket.ResolutionText = dto.ResolutionText.Trim();
            if (!string.IsNullOrWhiteSpace(ticket.ResolutionText) &&
                ticket.Status != TicketStatus.Closed)
            {
                ticket.Status = TicketStatus.Resolved;
            }

            ticket.UpdatedAt = DateTime.Now;

            await _ticketRepository.UpdateAsync(ticket);
            try
            {
                await _emailService.SendTicketResolutionUpdatedEmailAsync(ticket);
            }
            catch
            {
                // For now, ticket creation should not fail if email sending fails.
            }

            return TicketDto.FromModel(ticket);
        }

        private static void ValidateCreateTicket(CreateTicketDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new InvalidOperationException("Full name is required.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new InvalidOperationException("Email is required.");

            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new InvalidOperationException("Description is required.");

            if (!dto.Email.Contains("@"))
                throw new InvalidOperationException("Email is invalid.");
        }
    }
}
