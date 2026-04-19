using MyBlockMini.Api.Data;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Services.Implementations
{
    public class ClientService : IClientService
    {
        private readonly AppDataStore _dataStore;

        public ClientService(AppDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<ClientDto> GetAllClients()
        {
            return _dataStore.Clients
                .Select(client => new ClientDto
                {
                    Id = client.Id,
                    UserId = client.UserId,
                    FullName = client.FullName,
                    Email = client.Email,
                    AssignedTaxProUserId = client.AssignedTaxProUserId
                })
                .ToList();
        }

        public ClientDto? GetClientById(int id)
        {
            var client = _dataStore.Clients.FirstOrDefault(c => c.Id == id);

            if (client == null)
            {
                return null;
            }

            return new ClientDto
            {
                Id = client.Id,
                UserId = client.UserId,
                FullName = client.FullName,
                Email = client.Email,
                AssignedTaxProUserId = client.AssignedTaxProUserId
            };
        }
    }
}