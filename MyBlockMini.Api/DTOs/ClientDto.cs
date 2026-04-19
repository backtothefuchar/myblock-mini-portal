namespace MyBlockMini.Api.DTOs
{
    public class ClientDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public int AssignedTaxProUserId { get; set; }
    }
}