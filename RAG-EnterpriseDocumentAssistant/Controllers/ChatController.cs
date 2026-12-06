using Microsoft.AspNetCore.Mvc;
using RAG_EnterpriseDocumentAssistant.Services.Interfaces;

namespace RAG_EnterpriseDocumentAssistant.Controllers
{
	public class ChatController : Controller
	{
		private readonly IChatService _chatService;

		public ChatController(IChatService chatService)
		{
			_chatService = chatService;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var history = await _chatService.GetHistoryAsync();

			return View(history);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Ask(string question)
		{
			try
			{
				await _chatService.AskAsync(question);
			}
			catch (ArgumentException ex)
			{
				TempData["Error"] = ex.Message;
			}

			return RedirectToAction(nameof(Index));
		}
	}
}
