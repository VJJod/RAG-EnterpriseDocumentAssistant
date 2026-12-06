using Microsoft.AspNetCore.Mvc;
using RAG_EnterpriseDocumentAssistant.Services.Interfaces;

namespace RAG_EnterpriseDocumentAssistant.Controllers
{
	public class DocumentsController : Controller
	{
		private readonly IDocumentService _documentService;
		private readonly ILogger<DocumentsController> _logger;

		public DocumentsController(
			IDocumentService documentService,
			ILogger<DocumentsController> logger)
		{
			_documentService = documentService;
			_logger = logger;
		}

		public async Task<IActionResult> Index()
		{
			var documents = await _documentService.GetDocumentsAsync();

			return View(documents);
		}

		[HttpGet]
		public IActionResult Upload()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[RequestSizeLimit(21 * 1024 * 1024)]
		public async Task<IActionResult> Upload(IFormFile file)
		{
			try
			{
				await _documentService.UploadAsync(file);

				TempData["Success"] = "Document uploaded successfully.";

				return RedirectToAction(nameof(Index));
			}
			catch (ArgumentException ex)
			{
				ModelState.AddModelError("file", ex.Message);
				return View();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Document upload failed.");

				ModelState.AddModelError(
					"file",
					"An unexpected error occurred during upload.");

				return View();
			}
		}
	}
}
