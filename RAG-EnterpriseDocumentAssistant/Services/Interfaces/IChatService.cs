using RAG_EnterpriseDocumentAssistant.Models;

namespace RAG_EnterpriseDocumentAssistant.Services.Interfaces
{
    public interface IChatService
    {
        Task<ChatMessage> AskAsync(string question);

        Task<List<ChatMessage>> GetHistoryAsync();
    }
}
