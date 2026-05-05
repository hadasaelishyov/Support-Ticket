using Backend.Models;

namespace Backend.Services
{
    public interface IFileStorageService
    {
        Task<TicketImage?> SaveImageAsync(IFormFile? image);
    }
}
