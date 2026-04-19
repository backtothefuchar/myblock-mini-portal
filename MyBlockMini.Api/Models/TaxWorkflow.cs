namespace MyBlockMini.Api.Models
{
    public class TaxWorkflow
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string Status { get; set; } = "";
        public bool W2Received { get; set; }
        public bool IdVerified { get; set; }
        public bool ReturnReviewed { get; set; }
        public bool ReadyToFile { get; set; }
    }
}