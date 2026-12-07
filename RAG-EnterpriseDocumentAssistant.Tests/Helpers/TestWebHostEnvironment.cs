
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace RAG_EnterpriseDocumentAssistant.Tests.Helpers
{
    public class TestWebHostEnvironment : IWebHostEnvironment, IDisposable
    {
        public string ApplicationName { get; set; } =
            "RAG_EnterpriseDocumentAssistant.Tests";

        public IFileProvider WebRootFileProvider { get; set; } =
            new NullFileProvider();

        public string WebRootPath { get; set; } = string.Empty;

        public string EnvironmentName { get; set; } = "Development";

        public string ContentRootPath { get; set; }

        public IFileProvider ContentRootFileProvider { get; set; } =
            new NullFileProvider();

        public TestWebHostEnvironment()
        {
            // Create a unique temporary directory for each test.
            ContentRootPath = Path.Combine(
                Path.GetTempPath(),
                "EnterpriseDocumentAssistant.Tests",
                Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(ContentRootPath);

            WebRootPath = Path.Combine(ContentRootPath, "wwwroot");

            Directory.CreateDirectory(WebRootPath);
        }

        public void Dispose()
        {
            // Remove temporary files after the test.
            if (Directory.Exists(ContentRootPath))
            {
                Directory.Delete(ContentRootPath, recursive: true);
            }
        }
    }
}
