using MyBlockMini.Api.Data;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Models;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Services.Implementations
{
    public class DocumentService : IDocumentService
    {
        private readonly AppDataStore _dataStore;

        public DocumentService(AppDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public List<DocumentDto> GetDocumentsByClientId(int clientId)
        {
            return _dataStore.Documents
                .Where(d => d.ClientId == clientId)
                .Select(d => new DocumentDto
                {
                    Id = d.Id,
                    ClientId = d.ClientId,
                    FileName = d.FileName,
                    DocumentType = d.DocumentType,
                    UploadedAt = d.UploadedAt,
                    Status = d.Status
                })
                .ToList();
        }

        public DocumentDto AddDocument(AddDocumentDto request)
        {
            var nextId = _dataStore.Documents.Any()
                ? _dataStore.Documents.Max(d => d.Id) + 1
                : 1;

            var newDocument = new Document
            {
                Id = nextId,
                ClientId = request.ClientId,
                FileName = request.FileName,
                DocumentType = request.DocumentType,
                UploadedAt = DateTime.UtcNow,
                Status = request.Status
            };

            _dataStore.Documents.Add(newDocument);

            return new DocumentDto
            {
                Id = newDocument.Id,
                ClientId = newDocument.ClientId,
                FileName = newDocument.FileName,
                DocumentType = newDocument.DocumentType,
                UploadedAt = newDocument.UploadedAt,
                Status = newDocument.Status
            };
        }
    }
}