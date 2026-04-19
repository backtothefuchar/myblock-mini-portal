using Microsoft.AspNetCore.Mvc;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("client/{clientId}")]
        public ActionResult<List<MessageDto>> GetMessagesByClientId(int clientId)
        {
            var messages = _messageService.GetMessagesByClientId(clientId);
            return Ok(messages);
        }

        [HttpPost]
        public ActionResult<MessageDto> SendMessage(SendMessageDto request)
        {
            var createdMessage = _messageService.SendMessage(request);
            return Ok(createdMessage);
        }
    }
}