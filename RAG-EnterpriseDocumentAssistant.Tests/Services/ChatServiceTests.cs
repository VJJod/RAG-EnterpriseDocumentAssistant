
using RAG_EnterpriseDocumentAssistant.Models;
using RAG_EnterpriseDocumentAssistant.Services;
using Xunit;

namespace RAG_EnterpriseDocumentAssistant.Tests.Services
{
    public class ChatServiceTests
    {
        private readonly ChatService _chatService;

        public ChatServiceTests()
        {
            _chatService = new ChatService();
        }

        [Fact]
        public async Task AskAsync_ValidQuestion_ReturnsAssistantMessage()
        {
            // Arrange
            string question = "What is RAG?";

            // Act
            ChatMessage result = await _chatService.AskAsync(question);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Assistant", result.Role);
            Assert.NotEmpty(result.Message);
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.True(result.CreatedAt != default);
        }

        [Fact]
        public async Task AskAsync_ValidQuestion_StoresUserAndAssistantMessages()
        {
            // Arrange
            string question = "Explain Amazon Bedrock.";

            // Act
            ChatMessage result = await _chatService.AskAsync(question);

            List<ChatMessage> history =
                await _chatService.GetHistoryAsync();

            // Assert
            Assert.Contains(history, message =>
                message.Role == "User" &&
                message.Message == question);

            Assert.Contains(history, message =>
                message.Role == "Assistant" &&
                message.Id == result.Id);
        }

        [Fact]
        public async Task AskAsync_EmptyQuestion_ThrowsArgumentException()
        {
            // Arrange
            string question = string.Empty;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _chatService.AskAsync(question));
        }

        [Fact]
        public async Task AskAsync_NullQuestion_ThrowsArgumentException()
        {
            // Arrange
            string? question = null;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _chatService.AskAsync(question!));
        }

        [Fact]
        public async Task AskAsync_WhitespaceQuestion_ThrowsArgumentException()
        {
            // Arrange
            string question = "   ";

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _chatService.AskAsync(question));
        }

        [Fact]
        public async Task GetHistoryAsync_ReturnsExistingMessages()
        {
            // Arrange
            string question = "What is Amazon Bedrock?";

            await _chatService.AskAsync(question);

            // Act
            List<ChatMessage> history =
                await _chatService.GetHistoryAsync();

            // Assert
            Assert.NotNull(history);
            Assert.NotEmpty(history);

            Assert.Contains(history, message =>
                message.Message == question);
        }

        [Fact]
        public async Task GetHistoryAsync_ReturnsCopyOfMessages()
        {
            // Arrange
            await _chatService.AskAsync("Test question");

            // Act
            List<ChatMessage> firstHistory =
                await _chatService.GetHistoryAsync();

            int originalCount = firstHistory.Count;

            firstHistory.Clear();

            List<ChatMessage> secondHistory =
                await _chatService.GetHistoryAsync();

            // Assert
            Assert.Equal(originalCount, secondHistory.Count);
        }
    }
}
