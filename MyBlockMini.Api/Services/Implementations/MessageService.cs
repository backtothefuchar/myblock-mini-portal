using MyBlockMini.Api.Data;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Models;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Services.Implementations
{
    public class MessageService : IMessageService
    {
        private readonly AppDataStore _dataStore;

        public MessageService(AppDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<MessageDto> GetMessagesByClientId(int clientId)
        {
            return _dataStore.Messages
                .Where(m => m.ClientId == clientId)
                .OrderBy(m => m.SentAt)
                .Select(m => new MessageDto
                {
                    Id = m.Id,
                    ClientId = m.ClientId,
                    SenderUserId = m.SenderUserId,
                    SenderRole = m.SenderRole,
                    Content = m.Content,
                    SentAt = m.SentAt
                })
                .ToList();
        }

        public MessageDto SendMessage(SendMessageDto request)
        {
            var nextId = _dataStore.Messages.Any()
                ? _dataStore.Messages.Max(m => m.Id) + 1
                : 1;

            var newMessage = new Message
            {
                Id = nextId,
                ClientId = request.ClientId,
                SenderUserId = request.SenderUserId,
                SenderRole = request.SenderRole,
                Content = request.Content,
                SentAt = DateTime.UtcNow
            };

            _dataStore.Messages.Add(newMessage);

            return new MessageDto
            {
                Id = newMessage.Id,
                ClientId = newMessage.ClientId,
                SenderUserId = newMessage.SenderUserId,
                SenderRole = newMessage.SenderRole,
                Content = newMessage.Content,
                SentAt = newMessage.SentAt
            };
        }
    }
}