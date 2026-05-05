using Backend.DTOs;
using Backend.Models;

namespace Backend.Services
{
    public interface ITicketService
    {
        Task<TicketDto> CreateTicketAsync(CreateTicketDto dto);

        Task<TicketDto?> GetTicketByIdAsync(Guid id);

        Task<List<TicketDto>> GetAllTicketsAsync(
            TicketStatus? status,
            string? searchText);

        Task<TicketDto?> UpdateTicketStatusAsync(
            Guid id,
            UpdateTicketStatusDto dto);

        Task<TicketDto?> UpdateTicketResolutionAsync(
            Guid id,
            UpdateTicketResolutionDto dto);
    }
}
