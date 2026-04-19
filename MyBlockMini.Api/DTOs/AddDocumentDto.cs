namespace MyBlockMini.Api.DTOs
{
    public class AddDocumentDto
    {
        public int ClientId { get; set; }
        public string FileName { get; set; } = "";
        public string DocumentType { get; set; } = "";
        public string Status { get; set; } = "";
    }
}