using Microsoft.AspNetCore.Mvc;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet]
        public ActionResult<List<ClientDto>> GetAllClients()
        {
            var clients = _clientService.GetAllClients();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public ActionResult<ClientDto> GetClientById(int id)
        {
            var client = _clientService.GetClientById(id);

            if (client == null)
            {
                return NotFound($"Client with ID {id} was not found.");
            }

            return Ok(client);
        }
    }
}