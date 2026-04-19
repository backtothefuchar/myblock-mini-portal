namespace MyBlockMini.Api.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int SenderUserId { get; set; }
        public string SenderRole { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime SentAt { get; set; }
    }
}