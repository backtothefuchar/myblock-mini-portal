namespace MyBlockMini.Api.DTOs
{
    public class UpdateWorkflowStatusDto
    {
        public string Status { get; set; } = "";
        public bool W2Received { get; set; }
        public bool IdVerified { get; set; }
        public bool ReturnReviewed { get; set; }
        public bool ReadyToFile { get; set; }
    }
}