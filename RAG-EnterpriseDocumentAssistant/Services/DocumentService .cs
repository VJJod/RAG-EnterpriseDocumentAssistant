using RAG_EnterpriseDocumentAssistant.Models;
using RAG_EnterpriseDocumentAssistant.Services.Interfaces;

namespace RAG_EnterpriseDocumentAssistant.Services
{
	public class DocumentService : IDocumentService
	{
		private readonly IWebHostEnvironment _environment;
		private readonly ILogger<DocumentService> _logger;

		private static readonly List<Document> Documents = [];

		private static readonly HashSet<string> AllowedExtensions =
			new(StringComparer.OrdinalIgnoreCase)
			{
			".pdf",
			".docx"
			};

		private const long MaxFileSize = 20 * 1024 * 1024;

		public DocumentService(
			IWebHostEnvironment environment,
			ILogger<DocumentService> logger)
		{
			_environment = environment;
			_logger = logger;
		}

		public Task<List<Document>> GetDocumentsAsync()
		{
			lock (Documents)
			{
				return Task.FromResult(Documents.ToList());
			}
		}

		public async Task<Document> UploadAsync(IFormFile file)
		{
			if (file == null || file.Length == 0)
				throw new ArgumentException("Please select a file.");

			if (file.Length > MaxFileSize)
				throw new ArgumentException("Maximum file size is 20 MB.");

			var extension = Path.GetExtension(file.FileName);

			if (!AllowedExtensions.Contains(extension))
				throw new ArgumentException("Only PDF and DOCX files are supported.");

			var uploadDirectory = Path.Combine(
				_environment.ContentRootPath,
				"App_Data",
				"Uploads");

			Directory.CreateDirectory(uploadDirectory);

			// Generate a server-controlled filename.
			var storedFileName = $"{Guid.NewGuid():N}{extension}";

			var filePath = Path.Combine(uploadDirectory, storedFileName);

			await using (var stream = new FileStream(
				filePath,
				FileMode.CreateNew,
				FileAccess.Write,
				FileShare.None))
			{
				await file.CopyToAsync(stream);
			}

			var document = new Document
			{
				FileName = Path.GetFileName(file.FileName),
				ContentType = extension.Equals(".pdf",
					StringComparison.OrdinalIgnoreCase)
					? "application/pdf"
					: "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
				FileSize = file.Length,
				Status = "Uploaded"
			};

			lock (Documents)
			{
				Documents.Add(document);
			}

			_logger.LogInformation(
				"Document uploaded: {DocumentId}",
				document.Id);

			return document;
		}
	}
}
