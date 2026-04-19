using MyBlockMini.Api.Models;

namespace MyBlockMini.Api.Data
{
    public class AppDataStore
    {
        public List<User> Users { get; set; }
        public List<Client> Clients { get; set; }
        public List<Document> Documents { get; set; }
        public List<Message> Messages { get; set; }
        public List<TaxWorkflow> Workflows { get; set; }

        public AppDataStore()
        {
            Users = new List<User>
            {
                new User { Id = 1, Name = "Sarah Client", Email = "client1@demo.com", Role = "Client" },
                new User { Id = 2, Name = "Michael Client", Email = "client2@demo.com", Role = "Client" },
                new User { Id = 3, Name = "Tina TaxPro", Email = "taxpro1@demo.com", Role = "TaxPro" }
            };

            Clients = new List<Client>
            {
                new Client { Id = 1, UserId = 1, FullName = "Sarah Client", Email = "client1@demo.com", AssignedTaxProUserId = 3 },
                new Client { Id = 2, UserId = 2, FullName = "Michael Client", Email = "client2@demo.com", AssignedTaxProUserId = 3 }
            };

            Documents = new List<Document>
            {
                new Document
                {
                    Id = 1,
                    ClientId = 1,
                    FileName = "Sarah_W2_2025.pdf",
                    DocumentType = "W-2",
                    UploadedAt = DateTime.UtcNow.AddDays(-5),
                    Status = "Received"
                },
                new Document
                {
                    Id = 2,
                    ClientId = 1,
                    FileName = "Sarah_ID.png",
                    DocumentType = "Photo ID",
                    UploadedAt = DateTime.UtcNow.AddDays(-4),
                    Status = "Approved"
                },
                new Document
                {
                    Id = 3,
                    ClientId = 2,
                    FileName = "Michael_1099.pdf",
                    DocumentType = "1099",
                    UploadedAt = DateTime.UtcNow.AddDays(-2),
                    Status = "Pending Review"
                }
            };

            Messages = new List<Message>
            {
                new Message
                {
                    Id = 1,
                    ClientId = 1,
                    SenderUserId = 3,
                    SenderRole = "TaxPro",
                    Content = "Hi Sarah, I received your W-2. Please upload your photo ID next.",
                    SentAt = DateTime.UtcNow.AddDays(-4)
                },
                new Message
                {
                    Id = 2,
                    ClientId = 1,
                    SenderUserId = 1,
                    SenderRole = "Client",
                    Content = "Thanks, I just uploaded it.",
                    SentAt = DateTime.UtcNow.AddDays(-3)
                },
                new Message
                {
                    Id = 3,
                    ClientId = 2,
                    SenderUserId = 3,
                    SenderRole = "TaxPro",
                    Content = "Hi Michael, I see your 1099. I’m reviewing it now.",
                    SentAt = DateTime.UtcNow.AddDays(-1)
                }
            };

            Workflows = new List<TaxWorkflow>
            {
                new TaxWorkflow
                {
                    Id = 1,
                    ClientId = 1,
                    Status = "In Progress",
                    W2Received = true,
                    IdVerified = true,
                    ReturnReviewed = false,
                    ReadyToFile = false
                },
                new TaxWorkflow
                {
                    Id = 2,
                    ClientId = 2,
                    Status = "Waiting On Client",
                    W2Received = false,
                    IdVerified = false,
                    ReturnReviewed = false,
                    ReadyToFile = false
                }
            };
        }
    }
}