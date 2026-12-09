
using Amazon.BedrockRuntime;
using Amazon.S3;
using Amazon.Extensions.NETCore.Setup;


using RAG_EnterpriseDocumentAssistant.Services;
using RAG_EnterpriseDocumentAssistant.Services.Interfaces;
using RAG_EnterpriseDocumentAssistant.Services.Storage;
using RAG_EnterpriseDocumentAssistant.Models;

namespace RAG_EnterpriseDocumentAssistant
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // =====================================
            // MVC
            // =====================================
            builder.Services.AddControllersWithViews();

            // =====================================
            // Logging
            // =====================================
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // =====================================
            // AWS Configuration
            // =====================================
            var awsOptions = builder.Configuration.GetAWSOptions();

            builder.Services.AddDefaultAWSOptions(awsOptions);

            // =====================================
            // AWS Service Clients
            // =====================================
            builder.Services.AddAWSService<IAmazonS3>();
            builder.Services.AddAWSService<IAmazonBedrockRuntime>();

            // =====================================
            // Application AWS Settings
            // =====================================
            builder.Services.Configure<AwsSettings>(
                builder.Configuration.GetSection(
                    AwsSettings.SectionName));

            // =====================================
            // Application Services
            // =====================================
            builder.Services.AddSingleton<IDocumentService, DocumentService>();
            builder.Services.AddSingleton<IChatService, ChatService>();
            builder.Services.AddSingleton<IS3StorageService, S3StorageService>();

            // =====================================
            // Build Application
            // =====================================
            var app = builder.Build();

            // =====================================
            // HTTP Pipeline
            // =====================================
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
