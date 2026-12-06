using RAG_EnterpriseDocumentAssistant.Models;
using RAG_EnterpriseDocumentAssistant.Services.Interfaces;
using RAG_EnterpriseDocumentAssistant.Services;

namespace RAG_EnterpriseDocumentAssistant
{
	public class Program
	{
		public static void Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// MVC
			builder.Services.AddControllersWithViews();

			// AWS configuration
			builder.Services.Configure<AwsSettings>(
				builder.Configuration.GetSection("AwsSettings"));

			// Application services
			builder.Services.AddSingleton<IDocumentService, DocumentService>();
			builder.Services.AddSingleton<IChatService, ChatService>();

			// Logging
			builder.Logging.ClearProviders();
			builder.Logging.AddConsole();
			builder.Logging.AddDebug();

			var app = builder.Build();

			// HTTP pipeline
			if (!app.Environment.IsDevelopment())
			{
				app.UseExceptionHandler("/Home/Error");
				app.UseHsts();
			}

			app.UseHttpsRedirection();
			app.UseStaticFiles();

			app.UseRouting();

			app.UseAuthorization();

			app.MapControllerRoute(
				name: "default",
				pattern: "{controller=Home}/{action=Index}/{id?}");

			app.Run();
		}
	}
}
