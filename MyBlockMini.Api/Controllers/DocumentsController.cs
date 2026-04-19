using Microsoft.AspNetCore.Mvc;
using MyBlockMini.Api.DTOs;
using MyBlockMini.Api.Services.Interfaces;

namespace MyBlockMini.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;

        public DocumentsController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpGet("client/{clientId}")]
        public ActionResult<List<DocumentDto>> GetDocumentsByClientId(int clientId)
        {
            var documents = _documentService.GetDocumentsByClientId(clientId);
            return Ok(documents);
        }

        [HttpPost]
        public ActionResult<DocumentDto> AddDocument(AddDocumentDto request)
        {
            var createdDocument = _documentService.AddDocument(request);
            return Ok(createdDocument);
        }
    }
}