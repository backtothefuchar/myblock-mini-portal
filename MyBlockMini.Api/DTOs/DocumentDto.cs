namespace MyBlockMini.Api.DTOs
{
    public class DocumentDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string FileName { get; set; } = "";
        public string DocumentType { get; set; } = "";
        public DateTime UploadedAt { get; set; }
        public string Status { get; set; } = "";
    }
}