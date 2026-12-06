namespace RAG_EnterpriseDocumentAssistant.Models
{
	public class ChatMessage
	{
		public Guid Id { get; set; } = Guid.NewGuid();

		public string Role { get; set; } = string.Empty;

		public string Message { get; set; } = string.Empty;

		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
