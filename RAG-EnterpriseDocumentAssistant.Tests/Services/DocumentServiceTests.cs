
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using RAG_EnterpriseDocumentAssistant.Models;
using RAG_EnterpriseDocumentAssistant.Services;
using RAG_EnterpriseDocumentAssistant.Tests.Helpers;
using Xunit;

namespace RAG_EnterpriseDocumentAssistant.Tests.Services;

public class DocumentServiceTests : IDisposable
{
    private readonly string _tempDirectory;

    private readonly Mock<IWebHostEnvironment> _mockEnvironment;

    private readonly Mock<ILogger<DocumentService>> _mockLogger;

    private readonly DocumentService _documentService;

    private const long MaxFileSize = 20 * 1024 * 1024;

    public DocumentServiceTests()
    {
        // Arrange: Create isolated temporary directory.
        _tempDirectory = Path.Combine(
            Path.GetTempPath(),
            "EnterpriseDocumentAssistantTests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_tempDirectory);

        // Mock ASP.NET Core hosting environment.
        _mockEnvironment = new Mock<IWebHostEnvironment>();

        _mockEnvironment
            .SetupGet(x => x.ContentRootPath)
            .Returns(_tempDirectory);

        // Mock logger.
        _mockLogger = new Mock<ILogger<DocumentService>>();

        // Create actual service with mocked dependencies.
        _documentService = new DocumentService(
            _mockEnvironment.Object,
            _mockLogger.Object);
    }

    // -------------------------------------------------
    // TEST 1: Valid PDF Upload
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_ValidPdf_ReturnsDocument()
    {
        // Arrange
        const string fileName = "sample.pdf";

        var content = TestFileFactory.CreatePdfContent();

        using var stream = new MemoryStream(content);

        IFormFile file = TestFileFactory.Create(
            stream,
            fileName,
            "application/pdf");

        // Act
        Document result = await _documentService.UploadAsync(file);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(fileName, result.FileName);

        Assert.Equal("application/pdf", result.ContentType);

        Assert.Equal(content.Length, result.FileSize);

        Assert.NotEqual(Guid.Empty, result.Id);

        Assert.InRange(
            result.UploadedAt,
            DateTime.UtcNow.AddMinutes(-1),
            DateTime.UtcNow.AddMinutes(1));

        Assert.False(string.IsNullOrWhiteSpace(result.Status));
    }

    // -------------------------------------------------
    // TEST 2: Valid DOCX Upload
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_ValidDocx_ReturnsDocument()
    {
        // Arrange
        const string fileName = "sample.docx";

        var content = TestFileFactory.CreateDocxContent();

        using var stream = new MemoryStream(content);

        IFormFile file = TestFileFactory.Create(
            stream,
            fileName,
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document");

        // Act
        Document result = await _documentService.UploadAsync(file);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(fileName, result.FileName);

        Assert.Equal(content.Length, result.FileSize);

        Assert.NotEqual(Guid.Empty, result.Id);
    }

    // -------------------------------------------------
    // TEST 3: Invalid TXT Upload
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_InvalidTxtFile_ThrowsArgumentException()
    {
        // Arrange
        using var stream = new MemoryStream(
            System.Text.Encoding.UTF8.GetBytes("Invalid text file"));

        IFormFile file = TestFileFactory.Create(
            stream,
            "sample.txt",
            "text/plain");

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _documentService.UploadAsync(file));

        // Assert
        Assert.Equal(
            "Only PDF and DOCX files are supported.",
            exception.Message);
    }

    // -------------------------------------------------
    // TEST 4: Empty File Upload
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_EmptyFile_ThrowsArgumentException()
    {
        // Arrange
        using var stream = new MemoryStream();

        IFormFile file = TestFileFactory.Create(
            stream,
            "empty.pdf",
            "application/pdf");

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _documentService.UploadAsync(file));

        // Assert
        Assert.Equal(
            "Please select a file.",
            exception.Message);
    }

    // -------------------------------------------------
    // TEST 5: Null File Upload
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_NullFile_ThrowsArgumentException()
    {
        // Arrange
        IFormFile file = null!;

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _documentService.UploadAsync(file));

        // Assert
        Assert.Equal(
            "Please select a file.",
            exception.Message);
    }

    // -------------------------------------------------
    // TEST 6: File Exceeding 20 MB
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_FileExceeding20MB_ThrowsArgumentException()
    {
        // Arrange
        byte[] content = new byte[MaxFileSize + 1];

        using var stream = new MemoryStream(content);

        IFormFile file = TestFileFactory.Create(
            stream,
            "large.pdf",
            "application/pdf");

        // Act
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _documentService.UploadAsync(file));

        // Assert
        Assert.Equal(
            "Maximum file size is 20 MB.",
            exception.Message);
    }

    // -------------------------------------------------
    // TEST 7: Verify Physical File Creation
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_ValidPdf_CreatesPhysicalFile()
    {
        // Arrange
        var content = TestFileFactory.CreatePdfContent();

        using var stream = new MemoryStream(content);

        IFormFile file = TestFileFactory.Create(
            stream,
            "physical-test.pdf",
            "application/pdf");

        string uploadDirectory = Path.Combine(
            _tempDirectory,
            "App_Data",
            "Uploads");

        // Act
        await _documentService.UploadAsync(file);

        // Assert
        Assert.True(Directory.Exists(uploadDirectory));

        string[] files = Directory.GetFiles(uploadDirectory);

        Assert.Single(files);

        Assert.EndsWith(".pdf", files[0]);

        Assert.Equal(content, await File.ReadAllBytesAsync(files[0]));
    }

    // -------------------------------------------------
    // TEST 8: Verify Upload Directory
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_ValidFile_CreatesExpectedUploadDirectory()
    {
        // Arrange
        var content = TestFileFactory.CreatePdfContent();

        using var stream = new MemoryStream(content);

        IFormFile file = TestFileFactory.Create(
            stream,
            "directory-test.pdf",
            "application/pdf");

        string expectedDirectory = Path.Combine(
            _tempDirectory,
            "App_Data",
            "Uploads");

        // Act
        await _documentService.UploadAsync(file);

        // Assert
        Assert.True(Directory.Exists(expectedDirectory));

        Assert.Equal(
            expectedDirectory,
            Path.Combine(_tempDirectory, "App_Data", "Uploads"));
    }

    // -------------------------------------------------
    // TEST 9: Verify File Size and Metadata
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_ValidFile_ReturnsCorrectMetadata()
    {
        // Arrange
        const string fileName = "metadata.pdf";

        var content = TestFileFactory.CreatePdfContent();

        using var stream = new MemoryStream(content);

        IFormFile file = TestFileFactory.Create(
            stream,
            fileName,
            "application/pdf");

        // Act
        Document result = await _documentService.UploadAsync(file);

        // Assert
        Assert.NotEqual(Guid.Empty, result.Id);

        Assert.Equal(fileName, result.FileName);

        Assert.Equal("application/pdf", result.ContentType);

        Assert.Equal(content.Length, result.FileSize);

        Assert.True(result.UploadedAt != default);

        Assert.False(string.IsNullOrWhiteSpace(result.Status));
    }

    // -------------------------------------------------
    // TEST 10: Invalid Upload Does Not Save File
    // -------------------------------------------------

    [Fact]
    public async Task UploadAsync_InvalidFile_DoesNotCreateUploadedFile()
    {
        // Arrange
        using var stream = new MemoryStream(
            System.Text.Encoding.UTF8.GetBytes("Invalid"));

        IFormFile file = TestFileFactory.Create(
            stream,
            "invalid.txt",
            "text/plain");

        string uploadDirectory = Path.Combine(
            _tempDirectory,
            "App_Data",
            "Uploads");

        // Act
        await Assert.ThrowsAsync<ArgumentException>(
            () => _documentService.UploadAsync(file));

        // Assert
        if (Directory.Exists(uploadDirectory))
        {
            Assert.Empty(Directory.GetFiles(uploadDirectory));
        }
    }

    // -------------------------------------------------
    // CLEANUP
    // -------------------------------------------------

    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, recursive: true);
        }
    }
}
