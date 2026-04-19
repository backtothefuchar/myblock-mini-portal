using MyBlockMini.Api.DTOs;

namespace MyBlockMini.Api.Services.Interfaces
{
    public interface IClientService
    {
        List<ClientDto> GetAllClients();
        ClientDto? GetClientById(int id);
    }
}