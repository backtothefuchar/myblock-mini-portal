using MyBlockMini.Api.DTOs;

namespace MyBlockMini.Api.Services.Interfaces
{
    public interface IMessageService
    {
        List<MessageDto> GetMessagesByClientId(int clientId);
        MessageDto SendMessage(SendMessageDto request);
    }
}