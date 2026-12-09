
using Microsoft.Extensions.Logging.Abstractions;
using RAG_EnterpriseDocumentAssistant.Services;
using RAG_EnterpriseDocumentAssistant.Tests.Helpers;
using Xunit;

namespace RAG_EnterpriseDocumentAssistant.Tests.Integration
{
    public class DocumentServiceIntegrationTests
    {
        [Fact]
        public async Task UploadAsync_ValidPdf_CreatesPhysicalFileAndReturnsDocument()
        {
            // Arrange
            using var environment = new TestWebHostEnvironment();

            var logger = NullLogger<DocumentService>.Instance;

            var documentService = new DocumentService(
                environment,
                logger);

            const string fileName = "integration-test.pdf";

            var content = TestFileFactory.CreatePdfContent();

            using var stream = new MemoryStream(content);

            var file = TestFileFactory.Create(
                stream,
                fileName,
                "application/pdf");

            // Act
            var result = await documentService.UploadAsync(file);

            // Assert - Verify document metadata
            Assert.NotNull(result);
            Assert.Equal(fileName, result.FileName);
            Assert.Equal("application/pdf", result.ContentType);
            Assert.Equal(content.Length, result.FileSize);
            Assert.Equal("Uploaded", result.Status);

            // Assert - Verify physical file
            var uploadDirectory = Path.Combine(
                environment.ContentRootPath,
                "App_Data",
                "Uploads");

            Assert.True(Directory.Exists(uploadDirectory));

            var uploadedFiles = Directory.GetFiles(uploadDirectory);

            Assert.Single(uploadedFiles);

            var uploadedFilePath = uploadedFiles[0];

            Assert.EndsWith(
                ".pdf",
                uploadedFilePath,
                StringComparison.OrdinalIgnoreCase);

            Assert.True(File.Exists(uploadedFilePath));

            // Assert - Verify actual uploaded content
            var savedContent = await File.ReadAllBytesAsync(
                uploadedFilePath);

            Assert.Equal(content, savedContent);
        }
    }
}
