using RAG_EnterpriseDocumentAssistant.Models;
using RAG_EnterpriseDocumentAssistant.Services.Interfaces;

namespace RAG_EnterpriseDocumentAssistant.Services
{
    public class ChatService : IChatService
    {
        private static readonly List<ChatMessage> Messages = [];

        public Task<ChatMessage> AskAsync(string question)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                throw new ArgumentException("Question cannot be empty.");
            }

            var userMessage = new ChatMessage
            {
                Role = "User",
                Message = question
            };

            var assistantMessage = new ChatMessage
            {
                Role = "Assistant",
                Message = "Your question has been received. " +
                          "Amazon Bedrock RAG integration will be implemented in Day 4."
            };

            lock (Messages)
            {
                Messages.Add(userMessage);
                Messages.Add(assistantMessage);
            }

            return Task.FromResult(assistantMessage);
        }

        public Task<List<ChatMessage>> GetHistoryAsync()
        {
            lock (Messages)
            {
                return Task.FromResult(Messages.ToList());
            }
        }
    }
}