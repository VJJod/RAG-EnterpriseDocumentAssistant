using RAG_EnterpriseDocumentAssistant.Models;

namespace RAG_EnterpriseDocumentAssistant.Services.Interfaces
{
    public interface IDocumentService
    {
        Task<List<Document>> GetDocumentsAsync();

        Task<Document> UploadAsync(IFormFile file);
    }
}
