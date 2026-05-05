
using Backend.Models;
using System.Text.Json;

namespace Backend.Repositories
{
    public class JsonTicketRepository: ITicketRepository
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public JsonTicketRepository(IWebHostEnvironment environment)
        {
            var dataDirectory = Path.Combine(environment.ContentRootPath, "Data");

            if (!Directory.Exists(dataDirectory))
            {
                Directory.CreateDirectory(dataDirectory);
            }

            _filePath = Path.Combine(dataDirectory, "tickets.json");

            if (!File.Exists(_filePath))
            {
                var emptyDatabase = new JsonDatabase();
                var json = JsonSerializer.Serialize(emptyDatabase, GetJsonOptions());
                File.WriteAllText(_filePath, json);
            }
        }

        public async Task<List<Ticket>> GetAllAsync()
        {
            var database = await ReadDatabaseAsync();

            return database.Tickets;
        }

        public async Task<Ticket?> GetByIdAsync(Guid id)
        {
            var database = await ReadDatabaseAsync();

            return database.Tickets.FirstOrDefault(ticket => ticket.Id == id);
        }

        public async Task AddAsync(Ticket ticket)
        {
            await _semaphore.WaitAsync();

            try
            {
                var database = await ReadDatabaseUnsafeAsync();

                database.Tickets.Add(ticket);

                await WriteDatabaseUnsafeAsync(database);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task UpdateAsync(Ticket ticket)
        {
            await _semaphore.WaitAsync();

            try
            {
                var database = await ReadDatabaseUnsafeAsync();

                var index = database.Tickets.FindIndex(existingTicket => existingTicket.Id == ticket.Id);

                if (index == -1)
                {
                    return;
                }

                database.Tickets[index] = ticket;

                await WriteDatabaseUnsafeAsync(database);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private async Task<JsonDatabase> ReadDatabaseAsync()
        {
            await _semaphore.WaitAsync();

            try
            {
                return await ReadDatabaseUnsafeAsync();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private async Task<JsonDatabase> ReadDatabaseUnsafeAsync()
        {
            var json = await File.ReadAllTextAsync(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new JsonDatabase();
            }

            var database = JsonSerializer.Deserialize<JsonDatabase>(json, GetJsonOptions());

            return database ?? new JsonDatabase();
        }

        private async Task WriteDatabaseUnsafeAsync(JsonDatabase database)
        {
            var json = JsonSerializer.Serialize(database, GetJsonOptions());

            await File.WriteAllTextAsync(_filePath, json);
        }

        private static JsonSerializerOptions GetJsonOptions()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true
            };
        }
    }
}
