namespace MyBlockMini.Api.DTOs
{
    public class SendMessageDto
    {
        public int ClientId { get; set; }
        public int SenderUserId { get; set; }
        public string SenderRole { get; set; } = "";
        public string Content { get; set; } = "";
    }
}