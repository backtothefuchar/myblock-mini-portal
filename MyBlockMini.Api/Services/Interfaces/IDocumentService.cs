using MyBlockMini.Api.DTOs;

namespace MyBlockMini.Api.Services.Interfaces
{
    public interface IDocumentService
    {
        List<DocumentDto> GetDocumentsByClientId(int clientId);
        DocumentDto AddDocument(AddDocumentDto request);
    }
}